using AppControlVehiculos.AccesoDatos.Models;
using AppControlVehiculos.Entities;
using AppControlVehiculos.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppControlVehiculos.Repositorio.Implementaciones
{
    public class MarcaRepositorio : IMarcaRepositorio
    {
        private readonly DbAbb191BdvehiculosContext _db;
        public MarcaRepositorio(DbAbb191BdvehiculosContext db) 
        { 
            _db = db;
        }

        public async Task<List<Marca>> Listar() {

            return await _db.Marcas.Where(p=>p.Activo).ToListAsync();

        }
    }
}
