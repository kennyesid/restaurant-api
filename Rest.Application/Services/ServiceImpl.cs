using AutoMapper;
using Rest.Application.Config;
using Rest.Application.Const;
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
    public class ServiceImpl<E, T, R> : IService<E, T, R> where E : AuditTable where T : GenericDTO
    {
        private readonly IRepository<E> _repository;
        private readonly IMapper _mapper;
        private readonly IAuditService _auditService;
        protected IMapper Mapper => _mapper;
        protected IRepository<E> Repository => _repository;
        protected string NameTable;
        public ServiceImpl(IRepository<E> repository, 
            IMapper mapper,
            IAuditService auditService,
            string nameTable)
        {
            _repository = repository;
            _mapper = mapper;
            _auditService = auditService;
            NameTable = nameTable;
        }

        public async Task<T> FindById(long Id)
        {
            E entity = await this.FindEntityById(Id);
            return _mapper.Map<T>(entity);
        }

        public async Task<E> FindEntityById(long Id)
        {
            E? entity = await _repository.FindById(Id);
            if (entity == null)
            {
                //throw new BadRequestException("No se logro encontrar el recurso solicitado.");
                throw new Exception();
            }
            return entity;
        }

        public async Task<IEnumerable<T>> GetAll(string OrderBy = "Id", string? Include = null)
        {
            IEnumerable<E> list = _repository.GetAll(OrderBy, Include);
            IEnumerable<T> listDto = _mapper.Map<IEnumerable<T>>(list.ToList());
            return await Task.FromResult(listDto);
        }

        public async Task<T> Save(R Dto)
        {
            E entity = _mapper.Map<E>(Dto);
            //entity.CreatedBy = UserLogin.Info.UserName != null ? UserLogin.Info.UserName : "SYSTEM";
            entity.CreatedBy = "SYSTEM";
            E entityResponse = await _repository.Save(entity);
            await _auditService.Save(ActionAudit.CREATE, NameTable, "NUEVO REGISTRO", entityResponse.Id, entityResponse);
            return _mapper.Map<T>(entityResponse);
            //return null;
        }

        public async Task SaveAll(IEnumerable<R> Dtos)
        {
            foreach (R dto in Dtos)
            {
                await this.Save(dto);
            }
        }

        public async Task Update(E Entity)
        {
            //Entity.UpdateBy = UserLogin.Info.UserName;
            //Entity.UpdateAt = DateTime.Now;
            //await _auditService.Save(ActionAudit.UPDATE, NameTable, "ACTUALIZACIÓN DE REGISTRO", Entity.Id, Entity);
            //await _repository.Update(Entity);
        }

        public async Task UpdateAll(IEnumerable<E> Entities)
        {
            foreach (E entity in Entities)
            {
                await this.Update(entity);
            }
        }

        public async Task Delete(long Id)
        {
            E? entity = await _repository.FindById(Id);
            if (entity == null)
            {
                //throw new BadRequestException("No se logro encontrar el recurso solicitado para eliminar.");
                throw new Exception();
            }
            //entity.DeleteBy = UserLogin.Info.UserName;
            //entity.DeleteAt = DateTime.Now;
            //await _auditService.Save(ActionAudit.DELETE, NameTable, "ELIMINACIÓN DE REGISTRO", entity.Id, entity);
            //await _repository.Delete(entity);
            //return null;
        }

        public async Task DeleteAll(IEnumerable<long> Ids)
        {
            foreach (long id in Ids)
            {
                await this.Delete(id);
            }
        }
    }
}
