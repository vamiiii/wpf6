using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace WpfApp1
{
    public class Main : INotifyPropertyChanged
    {
        private Doctor _currentDoctor = new Doctor();
        private Patient _currentPatient = new Patient();
        private Patient _newPatient = new Patient();
        private string _loginDoctorId;
        private string _searchPatientId;
        private string _statusMessage = "Готово";
        private SystemInfo _systemInfo = new SystemInfo();

        public Doctor CurrentDoctor
        {
            get => _currentDoctor;
            set { _currentDoctor = value; OnPropertyChanged(); }
        }

        public Patient CurrentPatient
        {
            get => _currentPatient;
            set { _currentPatient = value; OnPropertyChanged(); }
        }

        public Patient NewPatient
        {
            get => _newPatient;
            set { _newPatient = value; OnPropertyChanged(); }
        }

        public string LoginDoctorId
        {
            get => _loginDoctorId;
            set { _loginDoctorId = value; OnPropertyChanged(); }
        }

        public string SearchPatientId
        {
            get => _searchPatientId;
            set { _searchPatientId = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public SystemInfo SystemInfo
        {
            get => _systemInfo;
            set { _systemInfo = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void UpdateSystemInfo()
        {
            SystemInfo.UpdateInfo();
            OnPropertyChanged(nameof(SystemInfo));
        }
        public int GenerateDoctorId()
        {
            try
            {
                var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "doctor_*.json");
                var maxId = files.Select(f =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(f);
                    var idStr = fileName.Replace("doctor_", "");
                    return int.TryParse(idStr, out int id) ? id : 0;
                }).DefaultIfEmpty(0).Max();

                return maxId + 1;
            }
            catch (Exception)
            {
                return 1;
            }
        }

        public int GeneratePatientId()
        {
            try
            {
                var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "patient_*.json");
                var maxId = files.Select(f =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(f);
                    var idStr = fileName.Replace("patient_", "");
                    return int.TryParse(idStr, out int id) ? id : 0;
                }).DefaultIfEmpty(0).Max();

                return maxId + 1;
            }
            catch (Exception)
            {
                return 1;
            }
        }
    }

    public class SystemInfo : INotifyPropertyChanged
    {
        private int _totalFiles;
        private int _doctorsCount;
        private int _patientsCount;

        public int TotalFiles
        {
            get => _totalFiles;
            set { _totalFiles = value; OnPropertyChanged(); }
        }

        public int DoctorsCount
        {
            get => _doctorsCount;
            set { _doctorsCount = value; OnPropertyChanged(); }
        }

        public int PatientsCount
        {
            get => _patientsCount;
            set { _patientsCount = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void UpdateInfo()
        {
            try
            {
                var currentDir = Directory.GetCurrentDirectory();
                var doctorFiles = Directory.GetFiles(currentDir, "doctor_*.json");
                var patientFiles = Directory.GetFiles(currentDir, "patient_*.json");

                TotalFiles = doctorFiles.Length + patientFiles.Length;
                DoctorsCount = doctorFiles.Length;
                PatientsCount = patientFiles.Length;
            }
            catch (Exception)
            {
                TotalFiles = 0;
                DoctorsCount = 0;
                PatientsCount = 0;
            }
        }
    }
}