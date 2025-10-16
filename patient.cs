using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace WpfApp1
{
    public class Patient : INotifyPropertyChanged
    {
        private int _id;
        private string _firstName = "Имя";
        private string _lastName = "Фамилия";
        private string _patronymic = "Отчество";
        private DateTime _birthDate = new DateTime(1990, 1, 1);
        private string _lastAppointment;
        private string _diagnosis = "Диагноз пациента";
        private string _recomendations = "Рекомендации пациента";

        public Patient()
        {
            LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
        }

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayId)); }
        }

        public string DisplayId => $"PAT{Id:D7}";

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

        public DateTime BirthDate
        {
            get => _birthDate;
            set { _birthDate = value; OnPropertyChanged(); OnPropertyChanged(nameof(Age)); OnPropertyChanged(nameof(BirthdayString)); }
        }

        public string BirthdayString => BirthDate.ToString("dd.MM.yyyy");

        public int Age => DateTime.Now.Year - BirthDate.Year -
                         (DateTime.Now.DayOfYear < BirthDate.DayOfYear ? 1 : 0);

        public string LastAppointment
        {
            get => _lastAppointment;
            set { _lastAppointment = value; OnPropertyChanged(); }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set { _diagnosis = value; OnPropertyChanged(); }
        }

        public string Recomendations
        {
            get => _recomendations;
            set { _recomendations = value; OnPropertyChanged(); }
        }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
        public string ShortInfo => $"{FullName}, {Age} лет";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(this, options);
            File.WriteAllText($"patient_{Id:D7}.json", json);
        }

        public static Patient LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return null;

                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<Patient>(json);
            }
            catch
            {
                return null;
            }
        }

        public static Patient LoadById(int patientId)
        {
            return LoadFromFile($"patient_{patientId:D7}.json");
        }

        public override string ToString() => $"{DisplayId} - {FullName}";
    }
}