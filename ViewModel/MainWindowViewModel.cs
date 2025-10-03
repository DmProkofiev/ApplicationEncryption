using ApplicationEncryption.Model;
using Microsoft.Win32;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace ApplicationEncryption.ViewModel
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private string _description = "Данное приложение FIBER Encryption Application разработано на бибилотеки Sodium. " +
                              "Sodium — это современная, простая в использовании криптографическая библиотека, " +
                              "предоставляющая надежные алгоритмы шифрования. В данном проекте реализована " +
                              "система шифрования/дешифрования файлов с использованием следующих компонентов:\n\n" +

                              "Разработчик: Прокофьев Дмитрий Леонидович\n\n" +

                              "КРИПТОГРАФИЧЕСКИЕ АЛГОРИТМЫ:\n" +
                              "• Argon2id - алгоритм хеширования паролей, победитель Password Hashing Competition 2015\n" +
                              "• XChaCha20-Poly1305 - аутентифицированное шифрование с высокой скоростью и безопасностью\n" +
                              "• Криптографически безопасная генерация случайных чисел\n\n" +

                              "ФОРМАТ ЗАШИФРОВАННОГО ФАЙЛА:\n" +
                              "Файл сохраняется в структуре: [СОЛЬ] + [НОНС] + [ДАННЫЕ]\n" +
                              "• Соль (12 байт) - обеспечивает уникальность для каждого файла\n" +
                              "• Нонс (24 байта) - гарантирует уникальность операции шифрования\n" +
                              "• Данные - зашифрованное содержимое исходного файла\n\n" +

                              "УНИКАЛЬНАЯ ОСОБЕННОСТЬ РЕАЛИЗАЦИИ:\n" +
                              "Разработана система АВТООПРЕДЕЛЕНИЯ размера соли при дешифровании.\n" +
                              "Проблема: разные версии библиотеки требуют разный размер соли (12 или 16 байт).\n" +
                              "Решение: при дешифровании система последовательно пробует оба варианта,\n" +
                              "что обеспечивает совместимость с файлами, зашифрованными в разных версиях.\n\n" +

                              "УРОВЕНЬ БЕЗОПАСНОСТИ:\n" +
                              "• Защита от атак перебора (brute-force) благодаря Argon2\n" +
                              "• Гарантия целостности данных через Poly1305\n" +
                              "• Уникальность каждой операции шифрования\n" +
                              "• Поддержка файлов любого типа и размера\n\n" +

                              "ПРЕИМУЩЕСТВА СИСТЕМЫ:\n" +
                              "• Обратная совместимость с различными версиями\n" +
                              "• Автоматическое определение параметров\n" +
                              "• Простота использования для конечного пользователя\n" +
                              "• Промышленный уровень надежности\n\n" +

                              "ТЕХНИЧЕСКИЕ ДЕТАЛИ:\n" +
                              "Библиотека: libsodium-net 1.4.0\n" +
                              "Платформа: .NET WPF с паттерном MVVM\n" +
                              "Архитектура: асинхронные операции";
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }
        private FileObject _file;
        public FileObject File
        {
            get => _file;
            set
            {
                _file = value;
                OnPropertyChanged(nameof(File));
            }
        }
        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }
        private bool _isProcessing;
        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                _isProcessing = value;
                OnPropertyChanged(nameof(IsProcessing));
            }
        }
        private double _progress;
        public double Progress
        {
            get => _progress;
            set
            {
                _progress = value;
                OnPropertyChanged(nameof(Progress));
            }
        }
        private RelayCommand _selectFileCommand;
        public RelayCommand SelectFileCommand
        {
            get
            {
                return _selectFileCommand ?? (_selectFileCommand = new RelayCommand(obj =>
                {
                    SelectFile();
                }
                ));

            }
        }
        private RelayCommand _encryptCommand;
        public RelayCommand EncryptCommand
        {
            get
            {
                return _encryptCommand ?? (_encryptCommand = new RelayCommand(
                   execute: obj => EncryptFile(),
                   canExecute: obj => CanProcess()
               ));
            }
        }
        private RelayCommand _decryptCommand;
        public RelayCommand DecryptCommand
        {
            get
            {
                return _decryptCommand ?? (_decryptCommand = new RelayCommand(
                    execute: obj => DecryptFile(),
                    canExecute: obj => CanProcess()
                ));
            }
        }

        private void SelectFile()
        {
            var openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                File = new FileObject
                {
                    FilePath = openFileDialog.FileName,
                    FileSize = new FileInfo(openFileDialog.FileName).Length
                };
                StatusMessage = $"Выбран файл: {File.FileName}";
            }
        }
        private bool CanProcess() => File != null && !string.IsNullOrEmpty(Password) && !IsProcessing;
        private async void EncryptFile() => await ProcessFile(true);
        private async void DecryptFile() => await ProcessFile(false);
        private async Task ProcessFile(bool encrypt)
        {
            if (!CanProcess()) return;

            IsProcessing = true;
            StatusMessage = encrypt ? "Шифрование..." : "Дешифрование...";

            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = encrypt ? "Encrypted files (*.enc)|*.enc" : "All files (*.*)|*.*",
                    FileName = encrypt ? $"{File.FileName}.enc" : File.FileName
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    if (encrypt)
                    {
                        await CryptoService.EncryptFileAsync(File.FilePath, saveFileDialog.FileName, Password);
                    }
                    else
                    {
                        await CryptoService.DecryptFileAsync(File.FilePath, saveFileDialog.FileName, Password);
                    }

                    StatusMessage = encrypt ? "Файл зашифрован!" : "Файл расшифрован!";
                    MessageBox.Show(StatusMessage, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
                Progress = 0;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
