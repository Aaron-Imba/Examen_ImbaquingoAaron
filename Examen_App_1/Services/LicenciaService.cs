using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using Entidades;
using Microsoft.Data.Sqlite;
using Dapper;
using Microsoft.Maui.Storage;
using System.Data.Common;

namespace Examen_App_1.Services
{
    internal class LicenciaService
    {
        private string connectionString;
        private SqliteConnection connection;

        public LicenciaService() 
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "transito.db");
            connectionString = $"Data Source={dbPath};";
            connection = new SqliteConnection(connectionString);
            connection.Open();

            // Crear la tabla de licencias si no existe
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS LicenciaConducir (
                    Id INTEGER PRIMARY KEY,
                    PuntosLicencia INTEGER NOT NULL,
                    NombreConductor TEXT NOT NULL,
                    TipoLicencia TEXT NOT NULL,
                    FechaCaducidad TEXT NOT NULL,
                    Activa INTEGER NOT NULL )"
            );
        }

        // CRUD de Licencias de Conducir

        // C-reate
        public LicenciaConducir Create(int id, int puntosLicencia, string nombreConductor, string tipoLicencia, DateTime fechaCaducidad, bool activa)
        {
            var nuevaLicencia = new LicenciaConducir
            {
                Id = id,
                PuntosLicencia = puntosLicencia,
                NombreConductor = nombreConductor,
                TipoLicencia = tipoLicencia,
                FechaCaducidad = fechaCaducidad,
                Activa = activa
            };

            var recordsAffected = connection.Execute(
                "INSERT INTO LicenciaConducir (Id, PuntosLicencia, NombreConductor, TipoLicencia, FechaCaducidad, Activa) " +
                "VALUES (@Id, @PuntosLicencia, @NombreConductor, @TipoLicencia, @FechaCaducidad, @Activa)",
                nuevaLicencia);

            if (recordsAffected == 0)
                throw new Exception("ERROR: NO SE PUDO CREAR LA LICENCIA.");

            return nuevaLicencia;
        }

        // R-ead by Id
        public LicenciaConducir ReadById(int id)
        {
            var data = connection.Query<LicenciaConducir>(
                "SELECT * FROM LicenciaConducir WHERE Id = @IdLicencia",
                new { IdLicencia = id })
                .ToList();

            if (data.Count == 0)
                throw new Exception("ERROR: NO SE ENCONTRÓ NINGUNA LICENCIA CON ESE ID.");

            return data[0];
        }

        // R-ead all
        public List<LicenciaConducir> ReadAll()
        {
            var data = connection.Query<LicenciaConducir>("SELECT * FROM LicenciaConducir").ToList();

            if (data.Count == 0)
                throw new Exception("NO HAY LICENCIAS REGISTRADAS EN LA BASE DE DATOS.");

            return data;
        }

        // U-pdate
        public void Update(int id, int puntosLicencia, string nombreConductor, string tipoLicencia, DateTime fechaCaducidad, bool activa)
        {
            var recordsAffected = connection.Execute(
                "UPDATE LicenciaConducir SET PuntosLicencia = @PuntosLicencia, NombreConductor = @NombreConductor, " +
                "TipoLicencia = @TipoLicencia, FechaCaducidad = @FechaCaducidad, Activa = @Activa " +
                "WHERE Id = @Id",
                new { Id = id, PuntosLicencia = puntosLicencia, NombreConductor = nombreConductor, TipoLicencia = tipoLicencia, FechaCaducidad = fechaCaducidad, Activa = activa });

            if (recordsAffected == 0)
                throw new Exception("ERROR: NO SE PUDO ACTUALIZAR. VERIFIQUE QUE EL ID EXISTA.");
        }

        // D-elete
        public void Delete(int id)
        {
            var recordsAffected = connection.Execute(
                "DELETE FROM LicenciaConducir WHERE Id = @IdLicencia",
                new { IdLicencia = id });

            if (recordsAffected == 0)
                throw new Exception($"ERROR: NO SE PUDO ELIMINAR. LA LICENCIA CON ID {id} NO EXISTE.");
        }
    }
}
