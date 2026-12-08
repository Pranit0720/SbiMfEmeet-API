using FluentValidation;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace SBIMF.eMeeting.Infra.Helper
{
    public static class ValidationHelper
    {
        public static bool IsValidChar(string data)
        {
            return Regex.IsMatch(data, @"^[a-zA-Z0-9]+$");
        }

        public static bool IsPasswordStrong(string data)
        {
            return Regex.IsMatch(data, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
        }
    }




    public class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
    {
        public UserCreateDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required")
                .Matches("^[a-zA-Z ]*$").WithMessage("First Name must contain only letters and spaces");

            When(x => !string.IsNullOrEmpty(x.LastName), () =>
            {
                RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required")
                .Matches("^[a-zA-Z ]*$").WithMessage("Last Name must contain only letters and spaces");

            });

            When(x => !string.IsNullOrEmpty(x.MiddleName), () =>
            {
                RuleFor(x => x.MiddleName)
                .NotEmpty().WithMessage("Last Name is required")
                .Matches("^[a-zA-Z ]*$").WithMessage("Middle Name must contain only letters and spaces");

            });

            RuleFor(x => x.UserName)
    .NotEmpty().WithMessage("UserName is required")
    .Matches("^[a-zA-Z][a-zA-Z0-9]*$").WithMessage("UserName must be alphanumeric and cannot start with a number")
    .MaximumLength(150).WithMessage(" username cannot exceed 50 characters.");




            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$")
                .WithMessage("Password must be at least 8 characters, contain uppercase, lowercase, digit, and special character")
                .Must((dto, password) => !string.Equals(password, dto.UserName, StringComparison.OrdinalIgnoreCase))
                .MaximumLength(150).WithMessage(" username cannot exceed 50 characters.")
                .WithMessage("Password must not be the same as the UserName");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm Password is required")
                .Equal(x => x.Password).WithMessage("Password and Confirm Password must match")
                .MaximumLength(150).WithMessage(" username cannot exceed 50 characters."); ;

            When(x => !string.IsNullOrEmpty(x.PANNo), () =>
            {
                RuleFor(x => x.PANNo)
                    .Matches(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$")
                    .WithMessage("Invalid PAN number format");
            });

            //When(x => !string.IsNullOrEmpty(x.EmailId), () =>
            //{
            //    RuleFor(x => x.EmailId)
            //        .EmailAddress()
            //        .WithMessage("Invalid email format");
            //});
            When(x => !string.IsNullOrEmpty(x.SecretaryEmailID1), () =>
            {
                RuleFor(x => x.SecretaryEmailID1)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });
            When(x => !string.IsNullOrEmpty(x.SecretaryEmailID2), () =>
            {
                RuleFor(x => x.SecretaryEmailID2)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });
            When(x => !string.IsNullOrEmpty(x.EmailID1), () =>
            {
                RuleFor(x => x.EmailID1)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });
            When(x => !string.IsNullOrEmpty(x.EmailID2), () =>
            {
                RuleFor(x => x.EmailID2)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });

            RuleFor(x => x).Must(x =>
            {
                var emails = new List<string?> {
                x.SecretaryEmailID1,
                x.SecretaryEmailID2,
                x.EmailID1,
                x.EmailID2
            }
                .Where(e => !string.IsNullOrEmpty(e))
                .Select(e => e!.Trim().ToLowerInvariant())  // normalize for case-insensitive comparison
                .ToList();

                return emails.Distinct().Count() == emails.Count;
            })
.WithMessage("Email addresses must be unique and not duplicated.");




            When(x => !string.IsNullOrEmpty(x.OfficeAddress), () =>
            {
                RuleFor(x => x.OfficeAddress)
                .NotEmpty().WithMessage("Office address is required")
                .MaximumLength(250).WithMessage("Office address too long")
                .Matches(@"^[a-zA-Z0-9\s,.\-/#]*$").WithMessage("Office address contains invalid characters");

            });
            When(x => !string.IsNullOrEmpty(x.ResidentialAddress), () =>
            {
                RuleFor(x => x.ResidentialAddress)
                .NotEmpty().WithMessage("Residential address is required")
                .MaximumLength(250).WithMessage("Residential Office address too long")
                .Matches(@"^[a-zA-Z0-9\s,.\-/#]*$").WithMessage("Residential Office address contains invalid characters");

            });

            // Optional Phone number validation if not null or empty
            When(x => !string.IsNullOrEmpty(x.Moblie), () =>
            {
                RuleFor(x => x.Moblie)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid mobile number format");
            });
            When(x => !string.IsNullOrEmpty(x.ResidencePhone), () =>
            {
                RuleFor(x => x.ResidencePhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Residence mobile number format");
            });
            When(x => !string.IsNullOrEmpty(x.OfficePhone), () =>
            {
                RuleFor(x => x.OfficePhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid office mobile number format");
            });

            When(x => !string.IsNullOrEmpty(x.SecretaryMobile), () =>
            {
                RuleFor(x => x.SecretaryMobile)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Secretary mobile number format");

            });
            When(x => !string.IsNullOrEmpty(x.SecretaryOfficePhone), () =>
            {
                RuleFor(x => x.SecretaryOfficePhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Secretary office mobile number format");

            });
            When(x => !string.IsNullOrEmpty(x.SecretaryResidentalPhone), () =>
            {
                RuleFor(x => x.SecretaryResidentalPhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Secretary Residental mobile number format");

            });

            RuleFor(x => x).Must(x =>
            {
                var phones = new List<string?> {
                    x.Moblie,
                    x.ResidencePhone,
                    x.OfficePhone,
                    x.SecretaryMobile,
                    x.SecretaryOfficePhone,
                    x.SecretaryResidentalPhone
                }
                .Where(p => !string.IsNullOrEmpty(p))
                .Select(p => p!.Trim())
                .ToList();

                return phones.Distinct(StringComparer.OrdinalIgnoreCase).Count() == phones.Count;
            })
            .WithMessage("Phone numbers must be unique and not duplicated.");


            // Optional DIN number validation if not null or empty
            When(x => !string.IsNullOrEmpty(x.DINNumber), () =>
            {
                RuleFor(x => x.DINNumber)
                    .Length(8).WithMessage("DIN Number must be exactly 8 characters")
                    .Matches("^[0-9]*$").WithMessage("DIN Number must be numeric");
            });

            // Validate that SendToChecker is either "Yes" or "No" (example)
            //RuleFor(x => x.SendToChecker)
            //    .NotEmpty().WithMessage("SendToChecker is required")
            //    .Must(x => x == "Yes" || x == "No")
            //    .WithMessage("SendToChecker must be either 'Yes' or 'No'");




            foreach (var prop in typeof(UserCreateDto).GetProperties()
            .Where(p => p.PropertyType == typeof(string)
                     && p.Name != nameof(UserCreateDto.EntityId)
                     && p.Name != nameof(UserCreateDto.OfficeAddress)
                     && p.Name != nameof(UserCreateDto.ResidentialAddress)))
                     //&& p.Name != nameof(UserCreateDto.ChairmanEntityId)))
            {
                RuleFor(x => (string?)prop.GetValue(x))
                    .MaximumLength(149)
                    .WithMessage($"{prop.Name} must be less than 150 characters");
            }
        }
    }


    public class UserUpdateDtoValidator : AbstractValidator<UserUpdateDto>
    {
        public  UserUpdateDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required")
                .Matches("^[a-zA-Z ]*$").WithMessage("First Name must contain only letters and spaces");

            When(x => !string.IsNullOrEmpty(x.LastName), () =>
            {
                RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required")
                .Matches("^[a-zA-Z ]*$").WithMessage("Last Name must contain only letters and spaces");

            });

            When(x => !string.IsNullOrEmpty(x.MiddleName), () =>
            {
                RuleFor(x => x.MiddleName)
                .NotEmpty().WithMessage("Last Name is required")
                .Matches("^[a-zA-Z ]*$").WithMessage("Middle Name must contain only letters and spaces");

            });

            RuleFor(x => x.UserName)
    .NotEmpty().WithMessage("UserName is required")
    .Matches("^[a-zA-Z][a-zA-Z0-9]*$").WithMessage("UserName must be alphanumeric and cannot start with a number");



            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$")
                .WithMessage("Password must be at least 8 characters, contain uppercase, lowercase, digit, and special character")
                .Must((dto, password) => !string.Equals(password, dto.UserName, StringComparison.OrdinalIgnoreCase))
                .WithMessage("Password must not be the same as the UserName");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm Password is required")
                .Equal(x => x.Password).WithMessage("Password and Confirm Password must match");

            When(x => !string.IsNullOrEmpty(x.PANNo), () =>
            {
                RuleFor(x => x.PANNo)
                    .Matches(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$")
                    .WithMessage("Invalid PAN number format");
            });

            //When(x => !string.IsNullOrEmpty(x.EmailId), () =>
            //{
            //    RuleFor(x => x.EmailId)
            //        .EmailAddress()
            //        .WithMessage("Invalid email format");
            //});
            When(x => !string.IsNullOrEmpty(x.SecretaryEmailID1), () =>
            {
                RuleFor(x => x.SecretaryEmailID1)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });
            When(x => !string.IsNullOrEmpty(x.SecretaryEmailID2), () =>
            {
                RuleFor(x => x.SecretaryEmailID2)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });
            When(x => !string.IsNullOrEmpty(x.EmailID1), () =>
            {
                RuleFor(x => x.EmailID1)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });
            When(x => !string.IsNullOrEmpty(x.EmailID2), () =>
            {
                RuleFor(x => x.EmailID2)
                    .EmailAddress()
                    .WithMessage("Invalid email format");
            });

            RuleFor(x => x).Must(x =>
            {
                var emails = new List<string?> {
                x.SecretaryEmailID1,
                x.SecretaryEmailID2,
                x.EmailID1,
                x.EmailID2
            }
                .Where(e => !string.IsNullOrEmpty(e))
                .Select(e => e!.Trim().ToLowerInvariant())  // normalize for case-insensitive comparison
                .ToList();

                return emails.Distinct().Count() == emails.Count;
            })
.WithMessage("Email addresses must be unique and not duplicated.");




            When(x => !string.IsNullOrEmpty(x.OfficeAddress), () =>
            {
                RuleFor(x => x.OfficeAddress)
                .NotEmpty().WithMessage("Office address is required")
                .MaximumLength(250).WithMessage("Office address too long")
                .Matches(@"^[a-zA-Z0-9\s,.\-/#]*$").WithMessage("Office address contains invalid characters");

            });
            When(x => !string.IsNullOrEmpty(x.ResidentialAddress), () =>
            {
                RuleFor(x => x.ResidentialAddress)
                .NotEmpty().WithMessage("Residential address is required")
                .MaximumLength(250).WithMessage("Residential Office address too long")
                .Matches(@"^[a-zA-Z0-9\s,.\-/#]*$").WithMessage("Residential Office address contains invalid characters");

            });

            // Optional Phone number validation if not null or empty
            When(x => !string.IsNullOrEmpty(x.Moblie), () =>
            {
                RuleFor(x => x.Moblie)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid mobile number format");
            });
            When(x => !string.IsNullOrEmpty(x.ResidencePhone), () =>
            {
                RuleFor(x => x.ResidencePhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Residence mobile number format");
            });
            When(x => !string.IsNullOrEmpty(x.OfficePhone), () =>
            {
                RuleFor(x => x.OfficePhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid office mobile number format");
            });

            When(x => !string.IsNullOrEmpty(x.SecretaryMobile), () =>
            {
                RuleFor(x => x.SecretaryMobile)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Secretary mobile number format");

            });
            When(x => !string.IsNullOrEmpty(x.SecretaryOfficePhone), () =>
            {
                RuleFor(x => x.SecretaryOfficePhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Secretary office mobile number format");

            });
            When(x => !string.IsNullOrEmpty(x.SecretaryResidentalPhone), () =>
            {
                RuleFor(x => x.SecretaryResidentalPhone)
                    .Matches(@"^\+?[0-9\s\-]{7,15}$") // Example: allows +, digits, spaces, hyphens; length 7-15
                    .WithMessage("Invalid Secretary Residental mobile number format");

            });

            RuleFor(x => x).Must(x =>
            {
                var phones = new List<string?> {
                    x.Moblie,
                    x.ResidencePhone,
                    x.OfficePhone,
                    x.SecretaryMobile,
                    x.SecretaryOfficePhone,
                    x.SecretaryResidentalPhone
                }
                .Where(p => !string.IsNullOrEmpty(p))
                .Select(p => p!.Trim())
                .ToList();

                return phones.Distinct(StringComparer.OrdinalIgnoreCase).Count() == phones.Count;
            })
            .WithMessage("Phone numbers must be unique and not duplicated.");


            // Optional DIN number validation if not null or empty
            When(x => !string.IsNullOrEmpty(x.DINNumber), () =>
            {
                RuleFor(x => x.DINNumber)
                    .Length(8).WithMessage("DIN Number must be exactly 8 characters")
                    .Matches("^[0-9]*$").WithMessage("DIN Number must be numeric");
            });

            // Validate that SendToChecker is either "Yes" or "No" (example)
            //RuleFor(x => x.SendToChecker)
            //    .NotEmpty().WithMessage("SendToChecker is required")
            //    .Must(x => x == "Yes" || x == "No")
            //    .WithMessage("SendToChecker must be either 'Yes' or 'No'");




            foreach (var prop in typeof(UserUpdateDto).GetProperties()
            .Where(p => p.PropertyType == typeof(string)
                     && p.Name != nameof(UserUpdateDto.EntityId)
                     && p.Name != nameof(UserUpdateDto.OfficeAddress)
                     && p.Name != nameof(UserUpdateDto.ResidentialAddress)
            && p.Name != nameof(UserUpdateDto.DeleteEntityId)))
            {
                RuleFor(x => (string?)prop.GetValue(x))
                    .MaximumLength(149)
                    .WithMessage($"{prop.Name} must be less than 150 characters");
            }
        }
    }




}
