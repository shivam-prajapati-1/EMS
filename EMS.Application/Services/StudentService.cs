using EMS.Domain.DTOs;
using EMS.Domain.Entities;
using EMS.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace EMS.Application.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public IEnumerable<StudentDTO> GetAllStudents()
        {
            return _studentRepository.GetAll().Select(s => new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                Mobile = s.Mobile
            });
        }

        public StudentDTO GetStudentById(int id)
        {
            var s = _studentRepository.GetById(id);
            return new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                Mobile = s.Mobile
            };
        }

        public void AddStudent(StudentDTO dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Mobile = dto.Mobile
            };
            _studentRepository.Add(student);
        }

        public void UpdateStudent(StudentDTO dto)
        {
            var student = new Student
            {
                Id = dto.Id,
                Name = dto.Name,
                Email = dto.Email,
                Mobile = dto.Mobile
            };
            _studentRepository.Update(student);
        }

        public void DeleteStudent(int id)
        {
            _studentRepository.Delete(id);
        }
    }
}
