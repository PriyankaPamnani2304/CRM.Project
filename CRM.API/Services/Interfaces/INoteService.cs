using CRM.API.DTOs.Contact;
using CRM.API.DTOs.Customer;
using CRM.API.DTOs.Note;

namespace CRM.API.Services.Interfaces
{
    public interface INoteService
    {
        Task<NoteResponseDto?> CreateNoteAsync(CreateNoteDto dto, int userId, string role);
        Task<List<NoteResponseDto>> GetAllNotesAsync(int userId, string role);
        Task<NoteResponseDto?> GetNoteByIdAsync(int id, int userId, string role);
        Task<NoteResponseDto?> UpdateNoteAsync(int id, UpdateNoteDto dto, int userId, string role);
        Task<bool> DeleteNoteAsync(int id, string role);
        Task<List<NoteResponseDto>> GetNotesByCustomerIdAsync(int customerId, int userId, string role);
    }
}
