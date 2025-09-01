using System;
using System.Windows.Forms;


namespace DelegateLab1Ex
{
        public partial class Form1 : Form
        {
            private CustomButton customButton;

            public Form1()
            {
                InitializeComponent();
                InitializeCustomButton();
            }

            private void InitializeCustomButton()
            {
                customButton = new CustomButton();
                customButton.Text = "Click Me!";
                customButton.Location = new System.Drawing.Point(100, 100);
                customButton.Size = new System.Drawing.Size(100, 30);
                this.Controls.Add(customButton);

                SubscribeToButtonClick();
            }

            private void SubscribeToButtonClick()
            {
                customButton.ButtonClicked += delegate
                {
                    MessageBox.Show("Button was clicked!");
                };
            }
        }

        public class CustomButton : Button
        {
            public delegate void ButtonClickedDelegate();
            public event ButtonClickedDelegate ButtonClicked;

            protected override void OnClick(EventArgs e)
            {
                base.OnClick(e);
                ButtonClicked?.Invoke();
            }
        }

}
