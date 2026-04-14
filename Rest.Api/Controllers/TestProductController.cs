using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rest.Application.Dtos;
using Rest.Application.Ports;
using Rest.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Rest.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TestProductController : CRUDController<TestProduct, TestProductDto, TestProductDto>
    {
        private readonly ITestProductService service;
        //public TestProductController(ITestProductService service) : base(service, "Nivel")
        public TestProductController(ITestProductService service) : base(service, null)
        {
            this.service = service;
        }

        [HttpPut("{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Update(
        [FromBody] TestProductDto Body,
        long Id
    )
        {
            await service.Update(Id, Body);
            return Ok();
        }
    }
}
