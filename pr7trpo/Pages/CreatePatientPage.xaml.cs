using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace pr7trpo.Pages
{
    public partial class CreatePatientPage : Page
    {
        private ObservableCollection<PatientItem> _patients;

        public CreatePatientPage(ObservableCollection<PatientItem> patients)
        {
            InitializeComponent();
            _patients = patients;

            GeneratePatientId();
            BirthdayDatePicker.SelectedDate = DateTime.Now;
        }

        private void GeneratePatientId()
        {
            Random rnd = new Random();
            string newId;

            do
            {
                newId = rnd.Next(1000000, 9999999).ToString();
            }
            while (File.Exists($"P_{newId}.json"));

            PatientIdTextBox.Text = newId;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                BirthdayDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            Patient newPatient = new Patient
            {
                LastName = LastNameTextBox.Text,
                Name = FirstNameTextBox.Text,
                MiddleName = MiddleNameTextBox.Text,
                Birthday = BirthdayDatePicker.SelectedDate.Value,
                PhoneNumber = PhoneTextBox.Text,
                Appointment = new ObservableCollection<Appointment>()
            };

            string patientId = PatientIdTextBox.Text;

            Json.SavePatient(newPatient, patientId);

            _patients.Add(new PatientItem(newPatient, patientId));

            MessageBox.Show($"Пациент создан. ID: {patientId}");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}