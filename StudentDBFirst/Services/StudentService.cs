using StudentDBFirst.Models;
using StudentDBFirst.Repository;
using StudentDBFirst.Services;

namespace StudentDBFirst.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _repository.GetAllStudentsAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _repository.GetStudentByIdAsync(id);
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            return await _repository.AddStudentAsync(student);
        }

        public async Task<Student> UpdateStudentAsync(int id, Student student)
        {
            var existingStudent = await _repository.GetStudentByIdAsync(id);

            if (existingStudent == null)
                return null;

            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Age = student.Age;
            existingStudent.Course = student.Course;

            return await _repository.UpdateStudentAsync(existingStudent);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _repository.DeleteStudentAsync(id);
        }
    }
}
