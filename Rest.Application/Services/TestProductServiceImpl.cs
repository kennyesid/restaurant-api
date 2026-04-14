using AutoMapper;
using Rest.Application.Dtos;
using Rest.Application.Ports;
using Rest.Domain.Entities;
using Rest.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Services
{
    public class TestProductServiceImpl : ServiceImpl<TestProduct, TestProductDto, TestProductDto>, ITestProductService
    {
        private readonly ITestProductRepository repository;
        //private readonly IParameterService parameterService;
        //private readonly IHolidayService holidayService;
        public TestProductServiceImpl(
            ITestProductRepository repository,
            //IParameterService parameterService,
            //IHolidayService holidayService,
            IMapper mapper,
            IAuditService auditService
            ) : base(repository, mapper, auditService, nameof(TestProduct))
        {
            this.repository = repository;
            //this.parameterService = parameterService;
            //this.holidayService = holidayService;
        }

        public async Task Update(long Id, TestProductDto Body)
        {
            string kkokok = string.Empty;
            //ViaticParameter viaticParameter = await this.FindEntityById(Id);
            //viaticParameter.Nivel = Body.Nivel;
            //viaticParameter.Description = Body.Description;
            //viaticParameter.Amount = Body.Amount;
            //viaticParameter.TravelTypeId = Body.TravelTypeId;
            //await this.repository.Update(viaticParameter);
        }
    }
}
