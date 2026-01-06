using AutoDataSync.Data;
using AutoDataSync.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDataSync.Services
{
    public class DataSyncService
    {
        private readonly SqlServerDbContext _sql;
        private readonly SqliteDbContext _sqlite;
        private readonly ILogger<DataSyncService> _logger;

        private const int BatchSize = 500;

        public DataSyncService(SqlServerDbContext sql, SqliteDbContext sqlite, ILogger<DataSyncService> logger)
        {
            _sql = sql;
            _sqlite = sqlite;
            _logger = logger;
        }

        public async Task SyncAsync()
        {
            _logger.LogInformation("Starting sync...");

            await syncEntityAsync<Product>(
                _sql.Products,
                _sqlite.Products,
                nameof(Product)
                );
            await syncEntityAsync<Brand>(
                _sql.Brands,
                _sqlite.Brands,
                nameof(Brand)
                );
        }

        private async Task syncEntityAsync<TEntity>(DbSet<TEntity> source, DbSet<TEntity> target, string entityName) where TEntity : BaseEntity
        {
            var syncState = await _sqlite.SyncStates.FirstOrDefaultAsync(x=> x.EntityName == entityName);
            var lastSync = syncState?.LastSyncedAt ?? DateTime.MinValue;

            while (true)
            {
                var batch = await source
                    .AsNoTracking()
                    .Where(x=>x.UpdatedAt > lastSync)
                    .OrderBy(x => x.UpdatedAt)
                    .Take(BatchSize)
                    .ToListAsync();
                if (!batch.Any())
                {
                    break;
                }
                foreach(var entity in batch)
                {
                    var existing = await target.FindAsync(entity.Id);
                    if(existing == null)
                    {
                        await target.AddAsync(entity);
                    }
                    else
                    {
                        _sqlite.Entry(existing).CurrentValues.SetValues(entity);
                    }
                    lastSync = entity.UpdatedAt;
                }
                await _sqlite.SaveChangesAsync();
            }
            if(syncState == null)
            {
                syncState = new SyncState
                {
                    EntityName = entityName,
                    LastSyncedAt = lastSync
                };
                await _sqlite.SyncStates.AddAsync(syncState);
            }
            else
            {
                syncState.LastSyncedAt = lastSync;
            }
            await _sqlite.SaveChangesAsync();
        }
    }
}
