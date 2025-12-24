using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace pr7trpo
{
    public class Patient : INotifyPropertyChanged
    {
        private string _lastName;
        private string _name;
        private string _middleName;
        private DateTime? _birthday;
        private string _phoneNumber;
        private ObservableCollection<Appointment> _appointment;

        public Patient()
        {
            LastName = "Иванов";
            Name = "Иван";
            MiddleName = "Иванович";
            Birthday = new DateTime(1990, 1, 1);
            PhoneNumber = "+71234567890";
            Appointment = new ObservableCollection<Appointment>
            {
                new Appointment
                {
                    Date = new DateTime(2025, 10, 2),
                    DoctorId = "12345",
                    Diagnosis = "ОРВИ",
                    Recommendations = "Обильное питье, постельный режим"
                },
                new Appointment
                {
                    Date = new DateTime(2025, 10, 9),
                    DoctorId = "12345",
                    Diagnosis = "ОРВИ",
                    Recommendations = "Продолжать лечение"
                }
            };
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (_phoneNumber != value)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<Appointment> Appointment
        {
            get => _appointment;
            set
            {
                if (_appointment != value)
                {
                    _appointment = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}