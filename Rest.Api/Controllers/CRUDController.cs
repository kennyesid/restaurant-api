using Microsoft.AspNetCore.Mvc;
using Rest.Application.Dtos;
using Rest.Application.Ports;
using System.ComponentModel.DataAnnotations;

namespace Rest.Api.Controllers
{
    public class CRUDController<E, T, R> : Controller where T : GenericDTO
    {
        private readonly IService<E, T, R> _service;
        protected string _orderBy;
        protected string? _include;
        public CRUDController(IService<E, T, R> service, string orderBy = "Id", string? include = null)
        {
            _service = service;
            _orderBy = orderBy;
            _include = include;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<T>>> GetAll(
            )
        {
            return Ok(await _service.GetAll(_orderBy, _include));
        }

        [HttpGet("{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<T>> GetById(
                long Id
            )
        {
            return Ok(await _service.FindById(Id));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<T>> Save(
                [FromBody] R Body
            )
        {
            T result = await _service.Save(Body);
            return CreatedAtAction(nameof(GetById), new { result.Id }, result);
        }

        [HttpDelete("{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Delete(
                long Id
            )
        {
            await _service.Delete(Id);
            return Ok();
        }
    }
}
