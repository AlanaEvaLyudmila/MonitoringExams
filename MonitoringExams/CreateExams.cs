using System.Text;
using System.Text.Json;

namespace MonitoringExams
{
    public partial class CreateExams : Form
    {
        RepositoryExams ex = new RepositoryExams();
        public CreateExams()
        {
            InitializeComponent();
            ex.LoadFromFile();
            ShowAllExams();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Exam exam = new Exam(textBoxSubject.Text, dateTimePickerDate.Value, dateTimePickerTime.Value.TimeOfDay);
            ex.AddExam(exam);
            ShowAllExams();
            textBoxSubject.Clear();
        }
        void ShowAllExams()
        {
            listViewExams.Items.Clear();
            foreach (Exam e in ex.GetAllExams())
            {
                ListViewItem item = new ListViewItem(e.Subject);

                item.SubItems.Add(e.DateToFormatString());
                item.SubItems.Add(e.TimeToFormatString());
                listViewExams.Items.Add(item);
            }
        }

        private void CreateExams_FormClosed(object sender, FormClosedEventArgs e)
        {
            ex.SaveToFile();
        }
    }
}
