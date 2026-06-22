using Microsoft.AspNetCore.Mvc;
using Rest.Application.Dtos;
using Rest.Application.Ports.Generic;
using Rest.Application.Ports.Product.Input;
using Rest.Application.Ports.Product.Output;

namespace Rest.Api.Controllers
{
    [Route("Api/Restaurant/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IGetAllProductInputPort GetAllProductInputPort;
        private readonly IGetAllProductOutputPort GetAllProductOutputPort;

        public ProductController(IGetAllProductInputPort GetAllProductInputPort
                                ,IGetAllProductOutputPort GetAllProductOutputPort) 
        { 
            this.GetAllProductInputPort = GetAllProductInputPort;
            this.GetAllProductOutputPort = GetAllProductOutputPort;
        }

        [HttpGet]
        [Route("GetAllProduct")]
        public async Task<IActionResult> Index()
        {
            await GetAllProductInputPort.Handle();
            var response = GetAllProductOutputPort.Content;
            return Ok(response);
        }
    }
}
