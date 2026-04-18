using DormitoryManagementSystem.Business.Services.Interfaces;
using DormitoryManagementSystem.DataAccess.Repositories;
using DormitoryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
            => await _unitOfWork.Students.GetAllAsync();

        public async Task<Student?> GetStudentByIdAsync(int id)
            => await _unitOfWork.Students.GetByIdAsync(id);

        public async Task<Student?> GetStudentByNumberAsync(string studentNumber)
        {
            var students = await _unitOfWork.Students.FindAsync(s => s.StudentNumber == studentNumber);
            return students.FirstOrDefault();
        }

        public async Task CreateStudentAsync(Student student)
        {
            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            _unitOfWork.Students.Update(student);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<HousingRecord>> ViewHousingHistoryAsync(int studentId)
            => await _unitOfWork.HousingRecords.FindAsync(h => h.StudentId == studentId);

        /// <summary>
        /// Student Report filtering: search by keyword and filter by building, year, status.
        /// </summary>
        public async Task<IEnumerable<Student>> SearchStudentsAsync(
            string? keyword, string? building, int? year, string? status)
        {
            var query = _unitOfWork.Students.Query();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(s => s.FullName.Contains(keyword) || s.StudentNumber.Contains(keyword));

            if (year.HasValue)
                query = query.Where(s => s.Year == year.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(s => s.Status == status);

            return await query.ToListAsync();
        }

        public async Task<Student?> GetStudentByUserIdAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user?.StudentId == null) return null;
            return await _unitOfWork.Students.GetByIdAsync(user.StudentId.Value);
        }
    }
}
