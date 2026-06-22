
using AppControlVehiculos.DTO.Response.Marca;
using AppControlVehiculos.DTO.Response.Modelo;
using AppControlVehiculos.Negocio.Interfaces;
using AppControlVehiculos.Repositorio.Implementaciones;
using AppControlVehiculos.Repositorio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppControlVehiculos.Negocio.Implementaciones
{
    public class MarcaNegocio : IMarcaNegocio
    {
        private readonly IMarcaRepositorio _marcaRepositorio;
        public MarcaNegocio(IMarcaRepositorio marcaRepositorio)
        {
            _marcaRepositorio = marcaRepositorio;
        }
        public async Task<List<MarcaResponse>> Listar()
        {

            var lista = await _marcaRepositorio.Listar();
            return lista.Select(p => new MarcaResponse
            {
                MarcaId = p.MarcaId,
                Nombre = p.Nombre
            }).ToList();
        }
    }
}
