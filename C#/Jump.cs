using System;
using System.Collections.Generic;
using System.Text;

//Создание интерфейсов

namespace C_
{
    interface IJump

    {
        // поле акссесор
        float speed { get; set; }

        void RobotRun(); // описываем метод (не реализовываем)

    }
}
