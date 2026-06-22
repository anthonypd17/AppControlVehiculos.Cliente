
using AppControlVehiculos.DTO.Response.Modelo;
using AppControlVehiculos.Negocio.Interfaces;
using AppControlVehiculos.Repositorio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppControlVehiculos.Negocio.Implementaciones
{
    public class ModeloNegocio : IModeloNegocio
    {
        private readonly IModeloRepositorio _modeloRepositorio;
        public ModeloNegocio(IModeloRepositorio modeloRepositorio)
        {
            _modeloRepositorio = modeloRepositorio;
        }
        public async Task<List<ModeloResponse>> Listar()
        {

            var lista = await _modeloRepositorio.Listar();
            return lista.Select(p => new ModeloResponse
            {
                ModeloId = p.ModeloId,
                Nombre = p.Nombre
            }).ToList();
        }
    }
}
