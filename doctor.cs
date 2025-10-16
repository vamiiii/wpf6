using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace WpfApp1
{
    public class Doctor : INotifyPropertyChanged
    {
        private int _id;
        private string _firstName = "Имя";
        private string _lastName = "Фамилия";
        private string _patronymic = "Отчество";
        private string _specialization = "Терапевт";
        private string _password = "Пароль";
        private DateTime _registrationDate = DateTime.Now;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayId)); }
        }

        public string DisplayId => $"DOC{Id:D5}";

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        public string Patronymic
        {
            get => _patronymic;
            set { _patronymic = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        public string Specialization
        {
            get => _specialization;
            set { _specialization = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public DateTime RegistrationDate
        {
            get => _registrationDate;
            set { _registrationDate = value; OnPropertyChanged(); }
        }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
        public string ShortName => $"{LastName} {FirstName.FirstOrDefault()}." +
                                 (string.IsNullOrEmpty(Patronymic) ? "" : $"{Patronymic.FirstOrDefault()}.");

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public bool ValidatePassword(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 6 &&
                   password.Any(char.IsDigit) && password.Any(char.IsLetter);
        }

        public void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(this, options);
            File.WriteAllText($"doctor_{Id:D5}.json", json);
        }

        public static Doctor LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return null;

                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<Doctor>(json);
            }
            catch
            {
                return null;
            }
        }

        public static Doctor LoadById(int doctorId)
        {
            return LoadFromFile($"doctor_{doctorId:D5}.json");
        }

        public override string ToString() => $"{DisplayId} - {FullName} ({Specialization})";
    }
}