using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsRepoController : ControllerBase
    {
        private readonly IUniversityRepository _repo;
        private readonly IMapper _mapper;

        public SchoolsRepoController(IUniversityRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // ─── GET : toutes les ecoles
        [HttpGet("get-all-schools")]
        public ActionResult<IEnumerable<School>> GetSchools()
        {
            return Ok(_repo.GetSchools());
        }

        // ─── GET avec DTO 
        [HttpGet("list-schools")]
        public ActionResult<IEnumerable<SchoolDto>> ListSchools()
        {
            return Ok(_repo.GetSchools().Select(s => _mapper.Map<SchoolDto>(s)));
        }

        // ─── GET par ID
        [HttpGet("get-school-by-id/{id}")]
        public ActionResult<School> GetSchool(int id)
        {
            var school = _repo.GetSchoolById(id);
            if (school == null) return NotFound();
            return Ok(school);
        }

        // ─── GET par nom 
        [HttpGet("search-by-name/{name}")]
        public ActionResult<IEnumerable<School>> SearchByName(string name)
        {
            return Ok(_repo.GetSchoolsByName(name));
        }

        // ─── POST 
        [HttpPost("create-school")]
        public ActionResult PostSchool(School school)
        {
            _repo.AddSchool(school);
            return Ok();
        }

        // ─── POST avec DTO
        [HttpPost("add-new-school")]
        public ActionResult AddSchool(SchoolDto newschool)
        {
            var school = _mapper.Map<School>(newschool);
            _repo.AddSchool(school);
            return Ok();
        }

        // ─── PUT
        [HttpPut("edit-school/{id}")]
        public ActionResult PutSchool(int id, School school)
        {
            if (id != school.Id) return BadRequest();
            _repo.UpdateSchool(school);
            return NoContent();
        }

        // ─── DELETE 
        [HttpDelete("delete-school/{id}")]
        public ActionResult DeleteSchool(int id)
        {
            var existing = _repo.GetSchoolById(id);
            if (existing == null) return NotFound();
            _repo.DeleteSchool(id);
            return NoContent();
        }
    }
}
