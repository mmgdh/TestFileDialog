using Microsoft.Win32;
using System.IO;
using System.Windows;
using TestFileDialog;
using MessageBox = System.Windows.MessageBox;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;

namespace WpfAsyncFileOperation
{
    public partial class AsyncFileSaver : Window
    {
        public AsyncFileSaver()
        {
            InitializeComponent();
        }

        // 点击按钮触发保存操作
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // 保存文件的完整流程：先显示对话框，再异步保存
            bool saveSuccess = await SaveFileAsync();

            if (saveSuccess)
            {
                MessageBox.Show("文件保存成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 异步保存文件的方法
        private async Task<bool> SaveFileAsync()
        {

            FileHelper fileHelper = new FileHelper();
            fileHelper.PickSingleFile("");
            return true;
            // 1. 创建并显示SaveFileDialog（必须在UI线程执行）
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
                DefaultExt = ".txt",
                AddExtension = true,
                Title = "保存文件"
            };

            // 显示对话框并获取用户选择
            bool? dialogResult = saveFileDialog.ShowDialog();
            if (dialogResult != true)
            {
                // 用户取消了操作
                return false;
            }

            string filePath = saveFileDialog.FileName;
            string contentToSave = "这是要保存到文件中的内容...\n可以是用户输入或其他数据。";

            try
            {
                // 2. 异步写入文件（在后台线程执行）
                // 使用ConfigureAwait(false)避免回到UI线程，提高性能
                await File.WriteAllTextAsync(filePath, contentToSave).ConfigureAwait(false);
                return true;
            }
            catch (IOException ex)
            {
                // 捕获IO异常并在UI线程显示错误信息
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"保存文件时发生错误: {ex.Message}", "错误",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                });
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"没有权限保存到该位置: {ex.Message}", "权限错误",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                });
                return false;
            }
        }
    }
}