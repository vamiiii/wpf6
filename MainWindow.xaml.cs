using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private Main _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new Main();
            DataContext = _viewModel;
            _viewModel.UpdateSystemInfo();
        }

        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            var doctor = _viewModel.CurrentDoctor;
            if (string.IsNullOrEmpty(doctor.FirstName) || string.IsNullOrEmpty(doctor.LastName) ||
                string.IsNullOrEmpty(doctor.Specialization) || string.IsNullOrEmpty(regPassword.Password))
            {
                _viewModel.StatusMessage = "Все поля обязательны для заполнения!";
                return;
            }

            if (regPassword.Password != confirmPassword.Password)
            {
                _viewModel.StatusMessage = "Пароли не совпадают!";
                return;
            }

            if (!doctor.ValidatePassword(regPassword.Password))
            {
                _viewModel.StatusMessage = "Пароль должен содержать минимум 6 символов, цифры и буквы!";
                return;
            }

            doctor.Id = _viewModel.GenerateDoctorId();
            doctor.Password = regPassword.Password;
            doctor.SaveToFile();

            _viewModel.StatusMessage = $"Доктор зарегистрирован! ID: {doctor.DisplayId}";
            _viewModel.UpdateSystemInfo();
        }

        private void ClearRegistrationForm(object sender, RoutedEventArgs e)
        {
            _viewModel.CurrentDoctor = new Doctor();
            regPassword.Clear();
            confirmPassword.Clear();
        }

        private void EntranceButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(_viewModel.LoginDoctorId, out int doctorId))
            {
                _viewModel.StatusMessage = "Неверный формат ID!";
                return;
            }

            var doctor = Doctor.LoadById(doctorId);
            if (doctor == null || doctor.Password != loginPassword.Password)
            {
                _viewModel.StatusMessage = "Неверный ID или пароль!";
                return;
            }

            _viewModel.CurrentDoctor = doctor;
            _viewModel.StatusMessage = $"Вход выполнен! Добро пожаловать, {doctor.FullName}";
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentDoctor.Id == 0)
            {
                _viewModel.StatusMessage = "Сначала войдите в систему!";
                return;
            }

            if (!int.TryParse(_viewModel.SearchPatientId, out int patientId))
            {
                _viewModel.StatusMessage = "Неверный формат ID пациента!";
                return;
            }

            var patient = Patient.LoadById(patientId);
            if (patient == null)
            {
                _viewModel.StatusMessage = "Пациент не найден!";
                return;
            }

            _viewModel.CurrentPatient = patient;
            _viewModel.StatusMessage = $"Пациент найден: {patient.FullName}";
        }

        private void PatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentPatient.Id == 0)
            {
                _viewModel.StatusMessage = "Сначала найдите пациента!";
                return;
            }

            _viewModel.CurrentPatient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            _viewModel.CurrentPatient.SaveToFile();

            _viewModel.StatusMessage = "Информация о пациенте обновлена!";
            _viewModel.UpdateSystemInfo();
        }

        private void AddPatButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentDoctor.Id == 0)
            {
                _viewModel.StatusMessage = "Сначала войдите в систему!";
                return;
            }

            var patient = _viewModel.NewPatient;
            if (string.IsNullOrEmpty(patient.FirstName) || string.IsNullOrEmpty(patient.LastName))
            {
                _viewModel.StatusMessage = "Имя и фамилия пациента обязательны!";
                return;
            }

            patient.Id = _viewModel.GeneratePatientId();
            patient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            patient.SaveToFile();

            _viewModel.StatusMessage = $"Пациент добавлен! ID: {patient.DisplayId}";
            _viewModel.NewPatient = new Patient();
            _viewModel.UpdateSystemInfo();
        }

        private void EditPatButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentPatient.Id == 0)
            {
                _viewModel.StatusMessage = "Сначала найдите пациента!";
                return;
            }

            _viewModel.CurrentPatient.SaveToFile();
            _viewModel.StatusMessage = "Изменения пациента сохранены!";
            _viewModel.UpdateSystemInfo();
        }
    }
}