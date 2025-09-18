using System.Windows.Threading;

namespace TestFileDialog
{
    public class FileHelper 
    {
        public string PickSingleFile(string filter = "|*.*")
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            string resultPath = null;

            if (!dispatcher.CheckAccess())
            {
                dispatcher.Invoke(() =>
                {
                    resultPath = ShowFileDialog(filter, false);
                });
            }
            else
            {
                resultPath = ShowFileDialog(filter, false);
            }

            return resultPath;
        }

        private string ShowFileDialog(string filter, bool multiselect)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = filter,
                Multiselect = multiselect
            };

            var result = openFileDialog.ShowDialog();
            return  openFileDialog.FileName;
        }
    }
}
