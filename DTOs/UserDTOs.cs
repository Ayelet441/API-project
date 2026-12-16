using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DTOs
{
    public record UserDTOResponse(int userId, string email, string firstName, string lastName);

    public record UserDTOResponseLogin(int userId, string email, string firstName, string lastName, string password);

    public record UserDTORequest([EmailAddress]string email, [Required] string firstName, [Required] string lastName, [Required] string password);

    public record UserDTOLogin([EmailAddress] string email, [Required] string password);
}
