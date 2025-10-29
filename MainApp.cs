using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormAndControl
{
    class MainApp:Form
    {
        static void Main(string[] args)
        {
            // 1. 컨트롤의 인스턴스 객체를 생성한다.
            Button button = new Button();

            // 2. 객체의 프로퍼티 값 지정
            button.Text = "Click Me!";
            button.Left = 100;
            button.Top = 50;

            // 3. 컨트롤_이벤트에 핸들러 등록
            button.Click += (object sender, EventArgs e) =>
            {
                MessageBox.Show("딸깍!");
            };

            // 4. Form에 컨트롤 추가
            MainApp form = new MainApp();
            form.Text = "Form & Control";
            form.Height = 150;            
            form.Controls.Add(button);

            // 5. 앱 실행
            Application.Run(form);
        }
    }
}
