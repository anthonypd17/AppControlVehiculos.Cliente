
using AppControlVehiculos.DTO.Response.Marca;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AppControlVehiculos.Negocio.Interfaces
{
    public interface IMarcaNegocio
    {

        Task<List<MarcaResponse>> Listar();

    }
}
