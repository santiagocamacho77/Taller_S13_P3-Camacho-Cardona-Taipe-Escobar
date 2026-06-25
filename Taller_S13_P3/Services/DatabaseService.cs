using SQLite;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Taller_S13_P3.Models;

namespace Taller_S13_P3.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public async Task InitializeAsync()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "farmacia.db");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Medicina>();
            await _database.CreateTableAsync<Factura>();
            await _database.CreateTableAsync<DetalleFactura>();

            await SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            var count = await _database.Table<Medicina>().CountAsync();
            if (count == 0)
            {
                var medicinas = new List<Medicina>
                {
                    new Medicina { Nombre = "Paracetamol",  Precio = 2.50m, Descripcion = "Analgésico",         Stock = 100 },
                    new Medicina { Nombre = "Ibuprofeno",   Precio = 3.75m, Descripcion = "Antiinflamatorio",   Stock = 80  },
                    new Medicina { Nombre = "Amoxicilina",  Precio = 8.90m, Descripcion = "Antibiótico",        Stock = 50  },
                    new Medicina { Nombre = "Aspirina",     Precio = 1.85m, Descripcion = "Analgésico",         Stock = 120 },
                    new Medicina { Nombre = "Omeprazol",    Precio = 5.60m, Descripcion = "Protector gástrico", Stock = 60  },
                    // Actividad 2: Dos nuevas medicinas agregadas
                    new Medicina { Nombre = "Losartán",     Precio = 12.30m, Descripcion = "Antihipertensivo",   Stock = 40  },
                    new Medicina { Nombre = "Metformina",   Precio = 6.45m, Descripcion = "Antidiabético oral",  Stock = 75  }
                };
                await _database.InsertAllAsync(medicinas);
            }
        }

        public async Task<List<Medicina>> GetMedicinasAsync()
        {
            await InitializeAsync();
            return await _database.Table<Medicina>().ToListAsync();
        }

        public async Task<int> SaveFacturaAsync(Factura factura, List<Medicina> medicinas)
        {
            await InitializeAsync();
            await _database.InsertAsync(factura);

            var facturaId = factura.Id;

            foreach (var medicina in medicinas.Where(m => m.Cantidad > 0))
            {
                var detalle = new DetalleFactura
                {
                    FacturaId = facturaId,
                    MedicinaId = medicina.Id,
                    NombreMedicina = medicina.Nombre,
                    Precio = medicina.Precio,
                    Cantidad = medicina.Cantidad,
                    Subtotal = medicina.Subtotal
                };
                await _database.InsertAsync(detalle);
            }
            return facturaId;
        }

        public async Task<List<DetalleFactura>> GetDetalleFacturaAsync(int facturaId)
        {
            await InitializeAsync();
            return await _database.Table<DetalleFactura>()
                .Where(d => d.FacturaId == facturaId)
                .ToListAsync();
        }
    }
}