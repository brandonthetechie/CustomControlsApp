using System;
using System.Drawing;
using System.Windows.Forms;

namespace CustomControlsApp
{
    public partial class ScrollCalendar : UserControl
    {
        // Свойства для 3 частей (часы/минуты/секунды или дни/месяцы/годы)
        public int Value1 { get; set; } = 12;
        public int Value2 { get; set; } = 30;
        public int Value3 { get; set; } = 45;

        public int Max1 { get; set; } = 23;
        public int Max2 { get; set; } = 59;
        public int Max3 { get; set; } = 59;

        public int Min1 { get; set; } = 0;
        public int Min2 { get; set; } = 0;
        public int Min3 { get; set; } = 0;

        // Переменная для отслеживания текущей части, над которой находится курсор мыши
        private int hoveredPart = 0;

        public ScrollCalendar()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Двойная буферизация для предотвращения мерцания экрана при перерисовке
            this.Size = new Size(240, 150); // Устанавливаем базовый размер элемента управления
            this.MouseWheel += ScrollCalendar_MouseWheel;
        }

        // Задание: "текущее значение в этом списке меняется колесиком мыши"
        private void ScrollCalendar_MouseWheel(object sender, MouseEventArgs e)
        {
            if (hoveredPart == 0) return;

            // Определяем направление прокрутки колесика
            int scrollDirection = e.Delta > 0 ? -1 : 1;

            if (hoveredPart == 1)
            {
                Value1 += scrollDirection;
                if (Value1 > Max1) Value1 = Min1;
                if (Value1 < Min1) Value1 = Max1;
            }
            else if (hoveredPart == 2)
            {
                Value2 += scrollDirection;
                if (Value2 > Max2) Value2 = Min2;
                if (Value2 < Min2) Value2 = Max2;
            }
            else if (hoveredPart == 3)
            {
                Value3 += scrollDirection;
                if (Value3 > Max3) Value3 = Min3;
                if (Value3 < Min3) Value3 = Max3;
            }
            Invalidate(); // Перерисовываем компонент
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int oldHover = hoveredPart;

            int columnWidth = this.Width / 3;
            if (e.X < columnWidth) hoveredPart = 1;
            else if (e.X < columnWidth * 2) hoveredPart = 2;
            else hoveredPart = 3;

            // Если курсор перешел на другую часть, обновляем графику
            if (oldHover != hoveredPart) Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hoveredPart = 0;
            Invalidate();
        }

        // Задание: "при наведении мышкой на нее открывается список (вверх и вниз)"
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int colWidth = this.Width / 3;
            int rowHeight = this.Height / 3;
            int midY = rowHeight;

            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;

            Font mainFont = new Font("Segoe UI", 20, FontStyle.Bold);
            Font sideFont = new Font("Segoe UI", 12, FontStyle.Regular);
            Brush textBrush = new SolidBrush(Color.Black);
            Brush lightBrush = new SolidBrush(Color.Gray);
            Pen borderPen = new Pen(Color.DarkGray, 2);

            // Отрисовка центральных прямоугольников (основное значение)
            Rectangle rect1 = new Rectangle(0, midY, colWidth, rowHeight);
            Rectangle rect2 = new Rectangle(colWidth, midY, colWidth, rowHeight);
            Rectangle rect3 = new Rectangle(colWidth * 2, midY, colWidth, rowHeight);

            g.DrawRectangle(borderPen, rect1);
            g.DrawRectangle(borderPen, rect2);
            g.DrawRectangle(borderPen, rect3);

            g.DrawString(Value1.ToString("00"), mainFont, textBrush, rect1, format);
            g.DrawString(Value2.ToString("00"), mainFont, textBrush, rect2, format);
            g.DrawString(Value3.ToString("00"), mainFont, textBrush, rect3, format);

            // Отрисовка выпадающего списка (сверху и снизу), ТОЛЬКО если курсор наведен
            if (hoveredPart != 0)
            {
                int activeValue = hoveredPart == 1 ? Value1 : (hoveredPart == 2 ? Value2 : Value3);
                int min = hoveredPart == 1 ? Min1 : (hoveredPart == 2 ? Min2 : Min3);
                int max = hoveredPart == 1 ? Max1 : (hoveredPart == 2 ? Max2 : Max3);

                int prevVal = activeValue - 1;
                if (prevVal < min) prevVal = max;

                int nextVal = activeValue + 1;
                if (nextVal > max) nextVal = min;

                int currentX = (hoveredPart - 1) * colWidth;

                // Верхний элемент (предыдущее значение)
                Rectangle topRect = new Rectangle(currentX, 0, colWidth, rowHeight);
                g.FillRectangle(Brushes.WhiteSmoke, topRect);
                g.DrawRectangle(Pens.LightGray, topRect);
                g.DrawString(prevVal.ToString("00"), sideFont, lightBrush, topRect, format);

                // Нижний элемент (следующее значение)
                Rectangle botRect = new Rectangle(currentX, midY + rowHeight, colWidth, rowHeight);
                g.FillRectangle(Brushes.WhiteSmoke, botRect);
                g.DrawRectangle(Pens.LightGray, botRect);
                g.DrawString(nextVal.ToString("00"), sideFont, lightBrush, botRect, format);
            }
        }

        // Обработка клика мыши (дополнительная возможность управлять кликами вместо колесика)
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (hoveredPart == 0) return;

            int rowHeight = this.Height / 3;
            int scrollDirection = 0;

            // Проверяем, куда нажал пользователь: на верхнюю или нижнюю часть?
            if (e.Y < rowHeight) scrollDirection = -1; // Нажата верхняя кнопка
            else if (e.Y > rowHeight * 2) scrollDirection = 1; // Нажата нижняя кнопка

            // Изменяем значения при клике на соответствующую область
            if (scrollDirection != 0)
            {
                if (hoveredPart == 1)
                {
                    Value1 += scrollDirection;
                    if (Value1 > Max1) Value1 = Min1;
                    if (Value1 < Min1) Value1 = Max1;
                }
                else if (hoveredPart == 2)
                {
                    Value2 += scrollDirection;
                    if (Value2 > Max2) Value2 = Min2;
                    if (Value2 < Min2) Value2 = Max2;
                }
                else if (hoveredPart == 3)
                {
                    Value3 += scrollDirection;
                    if (Value3 > Max3) Value3 = Min3;
                    if (Value3 < Min3) Value3 = Max3;
                }
                Invalidate();
            }
        }
    }
}