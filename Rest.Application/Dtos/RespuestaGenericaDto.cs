using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Dtos
{
    public class RespuestaGenericaDto<T>
    {
        public int Codigo { get; set; }
        public string Mensaje { get; set; } = "Operación exitosa";
        public T? Contenido { get; set; }
        private RespuestaGenericaDto() { }
        public static RespuestaGenericaDto<T> Exitoso(T contenido, int codigo = 200, string mensaje = "Operación exitosa")
        {
            return new RespuestaGenericaDto<T>
            {
                Codigo = (int)codigo,
                Mensaje = mensaje,
                Contenido = contenido,
            };
        }
        public static RespuestaGenericaDto<T> Falla(string mensaje, int codigo = 400)
        {
            return new RespuestaGenericaDto<T>
            {
                Codigo = (int)codigo,
                Mensaje = mensaje,
                Contenido = default,
            };
        }
    }
}
