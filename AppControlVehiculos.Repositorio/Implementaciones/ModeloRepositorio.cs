using AppControlVehiculos.AccesoDatos.Models;
using AppControlVehiculos.Entities;
using AppControlVehiculos.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppControlVehiculos.Repositorio.Implementaciones
{
    public class ModeloRepositorio : IModeloRepositorio
    {
        private readonly DbAbb191BdvehiculosContext _db;
        public ModeloRepositorio(DbAbb191BdvehiculosContext db)
        {
            _db = db;
        }

        public async Task<List<Modelo>> Listar()
        {

            return await _db.Modelos.Where(p => p.Activo).ToListAsync();

        }
    }
}
