using DataAccessLayer.Models;
using LibraryMS_API.Common;
using LibraryMS_API.Common.Enum;
using LibraryMS_API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Service.Repository.Author;
using Service.ViewModels.Author;
using Service.ViewModels.User;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthorsController : BaseController
    {
        private readonly IAuthor _authorService;
        private readonly ILogger<AuthorsController> _logger;

        public AuthorsController(IAuthor authorService, ILogger<AuthorsController> logger)
        {
            _authorService = authorService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ResultModel> GetAll()
        {
            var result = new ResultModel();
            try
            {
                var authors = await _authorService.GetAllAsync();
                if (authors != null && authors.Any())
                {
                    result.Message = "Success";
                    result.Data = authors;
                    result.RecordCount = authors.Count;
                    result.Code = (int)EnumRequestStatus.RequestStatus.Success;
                }
                else
                {
                    result.Message = "No data found.";
                    result.Code = (int)EnumRequestStatus.RequestStatus.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all authors");
                result.Message = $"An error occurred while fetching connection records: {ex.Message}";
                result.Code = (int)EnumRequestStatus.RequestStatus.InternalServerError;
            }
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ResultModel> GetById(int id)
        {
            var result = new ResultModel();
            try
            {
                var author = await _authorService.GetByIdAsync(id);
                if (author != null)
                {
                    result.Message = "Success";
                    result.Data = author;
                    result.RecordCount = 1;
                    result.Code = (int)EnumRequestStatus.RequestStatus.Success;
                }
                else
                {
                    result.Message = "No data found.";
                    result.Code = (int)EnumRequestStatus.RequestStatus.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting author by ID: {Id}", id);
                result.Message = $"An error occurred while fetching connection records: {ex.Message}";
                result.Code = (int)EnumRequestStatus.RequestStatus.InternalServerError;
            }
            return result;
        }

        [HttpPost]
        public async Task<ResultModel> Create([FromBody] AuthorRequestDto author)
        {
            var result = new ResultModel();
            try
            {
                if (ModelState.IsValid)
                {

                    var createdAuthor = await _authorService.CreateAsync(author);
                    result.Data = createdAuthor;
                }
                else
                {
                    result.Message = "Invalid data provided.";
                    result.Data = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    result.Code = Convert.ToInt16(EnumRequestStatus.RequestStatus.ValidationFailed);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating author");
                result.Message = $"An exception occurred: {ex.Message}";
                result.Code = Convert.ToInt16(EnumRequestStatus.RequestStatus.InternalServerError);
            }
            return result;
        }

        [HttpPut]
        public async Task<ResultModel> Update([FromBody] AuthorRequestDto author)
        {
            var result = new ResultModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var existingAuthor = await _authorService.UpdateAsync(author);
                    if (existingAuthor != null)
                    {
                        result.Message = "Success";
                        result.RecordCount = 1;
                        result.Code = (int)EnumRequestStatus.RequestStatus.Success;
                    }
                }
                else
                {
                    result.Message = "Invalid data provided.";
                    result.Data = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    result.Code = Convert.ToInt16(EnumRequestStatus.RequestStatus.ValidationFailed);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating author.");
                result.Message = $"An exception occurred: {ex.Message}";
                result.Code = Convert.ToInt16(EnumRequestStatus.RequestStatus.InternalServerError);
            }
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ResultModel> Delete(int id)
        {
            var result = new ResultModel();
            try
            {
                var rec = await _authorService.DeleteAsync(id);
                if (rec)
                {
                    result.Message = "Success";
                    result.RecordCount = 1;
                    result.Code = (int)EnumRequestStatus.RequestStatus.Success;
                }
                else result.Message= $"Author with ID {id} not found";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting author: {Id}", id);
                result.Message = $"An exception occurred: {ex.Message}";
                result.Code = Convert.ToInt16(EnumRequestStatus.RequestStatus.InternalServerError);
            }
            return result;
        }
    }
}

