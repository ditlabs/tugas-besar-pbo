using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using tugas_besar_pbo.Domain;

namespace tugas_besar_pbo
{
    public partial class QuizForm : Form
    {
        private Quiz? _quiz;
        private int _currentIndex = 0;
        private int _correctCount = 0;

        private Label lblQuestion;
        private Label lblProgress;
        private RadioButton rbOption1;
        private RadioButton rbOption2;
        private RadioButton rbOption3;
        private RadioButton rbOption4;
        private Button btnNext;

        public QuizForm()
        {
            InitializeComponent();

            lblQuestion = new Label();
            lblProgress = new Label();
            rbOption1 = new RadioButton();
            rbOption2 = new RadioButton();
            rbOption3 = new RadioButton();
            rbOption4 = new RadioButton();
            btnNext = new Button();

            Controls.Add(lblQuestion);
            Controls.Add(lblProgress);
            Controls.Add(rbOption1);
            Controls.Add(rbOption2);
            Controls.Add(rbOption3);
            Controls.Add(rbOption4);
            Controls.Add(btnNext);

            InitQuiz();
            ShowQuestion();
        }

        private void InitQuiz()
        {
            var questions = new List<Question>
            {
                new Question("Apa singkatan dari OOP?",
                    new List<string>{ "Object Only Programming", "Out Of Program", "Object Oriented Programming", "Order Of Processor" }, 2),

                new Question("Konsep untuk menyembunyikan detail internal?",
                    new List<string>{ "Inheritance", "Encapsulation", "Typing", "Debugging" }, 1),

                new Question("Hubungan IS-A adalah?",
                    new List<string>{ "Encapsulation", "Composition", "Inheritance", "Aggregation" }, 2),
            };

            _quiz = new Quiz("Quiz OOP Sederhana", questions);
        }

        private void ShowQuestion()
        {
            var q = _quiz.Questions[_currentIndex];

            lblQuestion.Text = q.Text;
            lblProgress.Text = $"Soal {_currentIndex + 1} dari {_quiz.Questions.Count}";

            rbOption1.Text = q.Options[0];
            rbOption2.Text = q.Options[1];
            rbOption3.Text = q.Options[2];
            rbOption4.Text = q.Options[3];

            rbOption1.Checked = rbOption2.Checked = rbOption3.Checked = rbOption4.Checked = false;

            btnNext.Text = (_currentIndex == _quiz.Questions.Count - 1) ? "Selesai" : "Next";
        }

        private int? GetSelectedIndex()
        {
            if (rbOption1.Checked) return 0;
            if (rbOption2.Checked) return 1;
            if (rbOption3.Checked) return 2;
            if (rbOption4.Checked) return 3;
            return null;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            var idx = GetSelectedIndex();
            if (idx == null)
            {
                MessageBox.Show("Pilih salah satu jawaban dulu.");
                return;
            }

            if (idx.Value == _quiz.Questions[_currentIndex].CorrectIndex)
                _correctCount++;

            _currentIndex++;

            if (_currentIndex >= _quiz.Questions.Count)
                FinishQuiz();
            else
                ShowQuestion();
        }

        private void FinishQuiz()
        {
            int total = _quiz.Questions.Count;
            int salah = total - _correctCount;
            double score = (double)_correctCount / total * 100;

            MessageBox.Show(
                $"Quiz selesai!\n\nBenar : {_correctCount}\nSalah : {salah}\nNilai : {score:F2}",
                "Hasil Quiz");

            Close();
        }
    }
}
