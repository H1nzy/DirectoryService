    using System.Text.RegularExpressions;
    using CSharpFunctionalExtensions;
    using Shared;

    namespace DirectoryService.Domain;

    public sealed partial record Address
    {
        public string City {get; private set;}
        public string Street {get; private set;}
        public string House {get; private set;}
        public string? Apartment {get; private set;}
        public const int MinLength = 2;
        public const int MaxLength = 20;

        private Address(string city, string street, string house, string? apartment)
        {
            City = city;
            Street = street;
            House = house;
            Apartment = apartment; // если есть
        }

        

        public static Result<Address, Errors> Create(string City, string Street, string House, string? Apartment)
        {
            List<Errorr> errors = [];
            // 1
            if (string.IsNullOrWhiteSpace(City))
                errors.Add(Errorr.Validation(
                    "city.name.is.empty",
                    "City не может быть пустым",
                    nameof(City)));
            else
            {
                var normalizedCity = City.Trim();
                if (normalizedCity.Length < MinLength || normalizedCity.Length > MaxLength)
                    errors.Add(Errorr.Validation(
                    "city.name.length.is.invalid",
                    $"City должен быть от {MinLength} до {MaxLength} символов",
                    nameof(City)));
            }
            // 2
            if (string.IsNullOrWhiteSpace(Street))
                errors.Add(Errorr.Validation(
                    "street.name.is.empty",
                    "Street не может быть пустым",
                    nameof(Street)));
            else
            {
                var normalizedStreet = Street.Trim();
                if (normalizedStreet.Length < MinLength || normalizedStreet.Length > MaxLength)
                    errors.Add(Errorr.Validation(
                    "street.name.length.is.invalid",
                    $"Street должен быть от {MinLength} до {MaxLength} символов",
                    nameof(Street)));
            }
            // 3
            if (string.IsNullOrWhiteSpace(House))
                errors.Add(Errorr.Validation(
                    "house.name.is.empty",
                    "House не может быть пустым",
                    nameof(House)));
            else
            {           
                var normalizedHouse = House.Trim();

                if (normalizedHouse.Length < 1 || normalizedHouse.Length > 4)
                    errors.Add(Errorr.Validation(
                    "house.name.length.is.invalid",
                    $"House должен быть от 1 до 4 символов",
                    nameof(House)));
            }
            // 4
            if (!string.IsNullOrWhiteSpace(Apartment))
            {
                var normalizedApartment = Apartment.Trim();
                if (normalizedApartment.Length < 1 || normalizedApartment.Length > 4)
                    errors.Add(Errorr.Validation(
                    "apartment.name.length.is.invalid",
                    $"Apartment должен быть от 1 до 4 символов",
                    nameof(Apartment)));
            }

            if (errors.Count > 0)
                return new Errors(errors);

            return Result.Success<Address, Errors>(new Address(City.Trim(), Street.Trim(), House.Trim(), Apartment?.Trim()));
        }
    }