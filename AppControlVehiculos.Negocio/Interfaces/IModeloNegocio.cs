using AppControlVehiculos.DTO.Response.Marca;
using AppControlVehiculos.DTO.Response.Modelo;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AppControlVehiculos.Negocio.Interfaces
{
    public interface IModeloNegocio
    {

        Task<List<ModeloResponse>> Listar();

    }
}
