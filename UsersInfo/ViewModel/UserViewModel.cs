using GalaSoft.MvvmLight.Command;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using UsersInfo.Core;
using UsersInfo.Data;
using UsersInfo.Data.SqlOperations;

namespace UsersInfo.ViewModel
{
    public class UserViewModel : INotifyPropertyChanged
    {
        #region Fields
        private IDataHelper<User> _dataHelper;
        private User user;
        private User? selectedUser; // Make SelectedUser nullable to fix CS8618
        private ObservableCollection<User> users;
        #endregion

        #region Properties
        public ICommand AddCommand { get;}
        public ICommand EditCommand { get;}
        public ICommand DeleteCommand { get;}
        public ICommand SaveCommand { get;}
        public string FullName
        {
            get
            {
                return this.user.FullName;
            }
            set
            {
                if (user.FullName != value)
                {
                    user.FullName = value;
                    OnPropertyChanged(nameof(user.FullName));
                }
            }
        }
        public string Email
        {
            get
            {
                return this.user.Email;
            }
            set
            {
                if (user.Email != value)
                {
                    user.Email = value;
                    OnPropertyChanged(nameof(user.Email));
                }
            }
        }
        public string PhoneNumber
        {
            get
            {
                return this.user.PhoneNumber;
            }
            set
            {
                if (user.PhoneNumber != value)
                {
                    user.PhoneNumber = value;
                    OnPropertyChanged(nameof(user.PhoneNumber));
                }
            }
        }
        public User SelectedUser
        {
            get
            {
                return selectedUser;
            }
            set
            {
                if (selectedUser != value)
                {
                    selectedUser = value;
                    OnPropertyChanged(nameof(SelectedUser));
                }
            }
        }
        public ObservableCollection<User> Users
        {
            get
            {
                return users;
            }
            set
            {
                if (users != value)
                {
                    users = value;
                    OnPropertyChanged(nameof(Users));
                }
            }
        }
        #endregion
        
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public UserViewModel()
        {
            user = new User();
            users = new ObservableCollection<User>();
            _dataHelper = new UserEntity();

            LoadData();
            AddCommand = new RelayCommand(AddData);
            EditCommand = new RelayCommand(EditData);
            SaveCommand = new RelayCommand(SaveData);
            DeleteCommand = new RelayCommand(DeleteData);
        }

        private async void DeleteData()
        {
            if (SelectedUser != null)
            {
                await _dataHelper.ReomveAsync(selectedUser.Id);
                LoadData();
            }
            else
            {
                MessageBox.Show("No Selected User", "Choses");
            }
        }

        private async  void SaveData()
        {
            // Use a local async function to handle the async logic
                if (selectedUser != null)
                {
                    user = new User
                    {
                        FullName = FullName,
                        PhoneNumber = PhoneNumber,
                        Email = Email,
                        Id = selectedUser.Id
                    };
                    await _dataHelper.EditAsync(user);
                }
                else
                {
                    user = new User
                    {
                        FullName = FullName,
                        PhoneNumber = PhoneNumber,
                        Email = Email,
                    };

                    await _dataHelper.AddAsync(user);
                }
            LoadData();
            }


        private void EditData()
        {
            if (SelectedUser != null)
            {
                SetData();
                Views.AddUser addUser = new Views.AddUser(this);
                addUser.Show();
            }
            else
            {
                MessageBox.Show("No Selected User","Choses");
            }
        }

       

        private void AddData()
        {
            ClearData();
            Views.AddUser addUser = new Views.AddUser(this);
            addUser.Show();
        }
        private void SetData()
        {
            if (selectedUser != null)
            {
                FullName = selectedUser.FullName;
                PhoneNumber = selectedUser.PhoneNumber ?? string.Empty;
                Email = selectedUser.Email ?? string.Empty;
            }
            else
            {
                ClearData();
            }
        }
        private void ClearData()
        {
            FullName = string.Empty;
            PhoneNumber = string.Empty;
            Email = string.Empty;
        }

        private async void LoadData()
        {

            users.Clear();
            foreach (User user in await _dataHelper.GetAllAsync())
            {
                users.Add(user);
            }
        }
    }
}
