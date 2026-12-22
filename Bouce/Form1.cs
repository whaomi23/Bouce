using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Bouce
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            Iniciar_Enemigo();
            Iniciar_BolasFuego();
            Inicar_BolasEnergia();

            Iniciar_Ball_Azul();
            Iniciar_Ball_Verde();
            Iniciar_Reyna();
            this.KeyPreview = true;
            this.KeyPress += Form1_KeyPress;
      
        }

       




        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a' || e.KeyChar == 'A')
            {
                // Mover a la izquierda
                Red_Ball.Left -= 10; // Cantidad de desplazamiento según tus necesidades
            }
            else if (e.KeyChar == 'd' || e.KeyChar == 'D')
            {
                // Mover a la derecha
                Red_Ball.Left += 10; // Cantidad de desplazamiento según tus necesidades
            }
        }

        private int Puntos = 0;
        private int Direccion_Enemigo = 0;
        private int Velocidad = 5;
        private int Direccion_Movimiento = 1;
        private Timer timerBolasFuego = new Timer();
        private SoundPlayer soundPlayerFondo;
        private Label Gameover;
        private void Iniciar_Enemigo()
        {
            Timer Enemigo = new Timer();
            Enemigo.Interval = 1;
            Enemigo.Tick += Enemigo_Tick;
            Enemigo.Start();
            // Audio_Enemigo();
         
            }




     private void  Iniciar_BolasFuego()
     {
            timerBolasFuego.Interval = 1000; // Intervalo de 1 segundo 
            timerBolasFuego.Tick += TimerBolasFuego_Tick;
            timerBolasFuego.Start();

            soundPlayerFondo = new SoundPlayer(Properties.Resources.Risa); //  sonido de fondo al colsinoar con las bolas de eenrgia

            // Iniciar la tarea para reproducir el sonido de fondo en segundo plano
     }



        private void TimerBolasFuego_Tick(object sender, EventArgs e)
        {
            // Crear una nueva bola de fuego
            PictureBox bolaFuego = new PictureBox();
            bolaFuego.Image = Properties.Resources.BolaFuegoMal; // Asigna la imagen de la bola de fuego
            bolaFuego.SizeMode = PictureBoxSizeMode.StretchImage;
            bolaFuego.Size = new Size(40, 40); // Tamaño de la bola de fuego
            bolaFuego.Location = new Point(Enemigo_Boss.Left + (Enemigo_Boss.Width / 2), Enemigo_Boss.Bottom);
            Controls.Add(bolaFuego); // Agrega la bola de fuego al formulario

            // Mover la bola de fuego hacia abajo
            Timer moverBolaFuego = new Timer();
            moverBolaFuego.Interval = 20; // Intervalo de movimiento de la bola de fuego

            moverBolaFuego.Tick += (s, args) =>
            {
                if (bolaFuego.Bottom >= ClientSize.Height)
                {
                    // La bola de fuego ha alcanzado la parte inferior del formulario, la eliminamos
                    moverBolaFuego.Stop();
                    Controls.Remove(bolaFuego);
                    bolaFuego.Dispose();
                }
                else
                {
                    bolaFuego.Top += 10; // Velocidad de movimiento hacia abajo 

                    if (bolaFuego.Bounds.IntersectsWith(Red_Ball.Bounds))
                    {
                        // Colisión con la bola roja (Red_Ball)
                        // Restar 10 puntos si hay más de 10, de lo contrario restar todos los puntos
                        Puntos -= (Puntos > 10) ? 10 : Puntos;

                        // Mostrar el puntaje actual en el formulario
                        Puntos_Obtenidos.Text = "Puntos: " + Puntos.ToString();

                        if (Puntos <= 0)
                        {
                            GameOv.Text = "GAME OVER";
                            GameOv.Visible = true;
                            GameOv.Font = new Font("Arial", 56, FontStyle.Bold);
                            GameOv.ForeColor = Color.Black;
                            GameOv.Location = new Point((this.ClientSize.Width - GameOv.Width) / 2, (this.ClientSize.Height - GameOv.Height) / 2);


                            // Detener el timer de las bolas de fuego para evitar que sigan apareciendo
                            timerBolasFuego.Stop();

                            // Detener el timer de las bolas de energía
                            timerBolaEnergia_Azul.Stop();

                            Red_Ball.Image = Properties.Resources.Red_Ball_Explosion;
                            aplastaReinaTimer.Start();

                        }
                    }
                }
            };

            moverBolaFuego.Start();
        }

        private void Enemigo_Tick(object sender, EventArgs e)
        {
            Direccion_Enemigo += Velocidad * Direccion_Movimiento;

            // Verifica si la imagen se ha movido fuera del PictureBox
            if (Direccion_Enemigo >= Enemigo_Boss.Parent.Width - Enemigo_Boss.Width)
            {
                Direccion_Movimiento = -1;
            }

            else if (Direccion_Enemigo <= 0)
            {
                Direccion_Movimiento = 1;
            }

            // Actualiza la posición de la imagen
            Enemigo_Boss.Location = new Point((int)Direccion_Enemigo, Enemigo_Boss.Location.Y);

          

        }


        private int Direccion_Ball_Azul = 0;
        private int Velocidad_Azul = 5;
        private int Direccion_Movimiento_Azul = 1;
        private Timer timerBolaEnergia_Azul = new Timer();


        private void Iniciar_Ball_Azul()
        {
            Timer Ball_Azul_Personaje = new Timer();
            Ball_Azul_Personaje.Interval = 1;
            Ball_Azul_Personaje.Tick += Ball_Azul_Personaje_Tick;
            Ball_Azul_Personaje.Start();

        

        }


        private void Inicar_BolasEnergia()
        {
            timerBolaEnergia_Azul.Interval = 1000; // Intervalo de 1 segundo 
            timerBolaEnergia_Azul.Tick += TimerBolasEnergia_Tick;
            timerBolaEnergia_Azul.Start();

        }

        private void TimerBolasEnergia_Tick(object sender, EventArgs e)
        {
            PictureBox Bolas_Energia = new PictureBox();
            Bolas_Energia.Image = Properties.Resources.Energia_bola; // Asigna la imagen de la bola de Energia
            Bolas_Energia.SizeMode = PictureBoxSizeMode.StretchImage;
            Bolas_Energia.Size = new Size(30, 30); // Tamaño de la bola de Energia 
            Bolas_Energia.Location = new Point(Ball_Azul.Left + (Ball_Azul.Width / 2), Ball_Azul.Bottom);
            Controls.Add(Bolas_Energia); // Agrega la bola de Energia al formulario


            PictureBox Bolas_Energia2 = new PictureBox();
            Bolas_Energia2.Image = Properties.Resources.Bola_EneAzul;
            Bolas_Energia2.SizeMode = PictureBoxSizeMode.StretchImage;
            Bolas_Energia2.Size = new Size(30, 30);
            Bolas_Energia2.Location = new Point(Ball_Verde.Left + (Ball_Verde.Width / 2), Ball_Verde.Bottom + 50);
            Controls.Add(Bolas_Energia2);

            System.Media.SoundPlayer soundPlayer = new System.Media.SoundPlayer(Properties.Resources.EnergiaSonido1);


            // Mover la bola de Energia hacia abajo
            Timer moverBolaEnergia = new Timer();
            moverBolaEnergia.Interval = 20; // Intervalo de movimiento de la bola de energia 
            moverBolaEnergia.Tick += (s, args) =>
            {
                if (Bolas_Energia.Bottom >= ClientSize.Height)
                {
                    // La bola de energia ha alcanzado la parte inferior del formulario, la eliminamos
                    moverBolaEnergia.Stop();
                    Controls.Remove(Bolas_Energia);
                    Bolas_Energia.Dispose();
                }
                else
                {
                    Bolas_Energia.Top += 10; // Velocidad de movimiento hacia abajo 
                    if (Bolas_Energia.Bounds.IntersectsWith(Red_Ball.Bounds))
                    {
                        Puntos += 1; // Incrementar los puntos

                        // Actualizar la etiqueta de puntos si tienes un control Label llamado "Puntos_Obtenidos"
                        Puntos_Obtenidos.Text = "Puntos: " + Puntos.ToString();
                        soundPlayer.Play();
                        moverBolaEnergia.Stop();
                        Controls.Remove(Bolas_Energia);
                        Bolas_Energia.Dispose();



                        if (Puntos >= 100)
                        {
                            Enemigo_Boss.Image = new Bitmap(Properties.Resources.Enemigo_Muerto, new Size(256, 256));

                            // Ajustar la posición inicial de la reina en la posición actual de la Red_Ball
                            Reyna_Ball.Location = new Point(Red_Ball.Location.X, Red_Ball.Location.Y);

                            DescensoReina();

                            Ganador.Text = "HAS GANADO :)";
                            Ganador.Visible = true;
                            Ganador.Font = new Font("Arial", 56, FontStyle.Bold);
                            Ganador.ForeColor = Color.Black;
                            Ganador.Location = new Point((this.ClientSize.Width - GameOv.Width) / 2, (this.ClientSize.Height - GameOv.Height) / 2);



                        }
                        else
                        {
                            int puntosFaltantes = 100 - Puntos;
                            PuntosFaltantes.Text = "Puntos faltantes: " + puntosFaltantes.ToString();
                        }
                    }
                }
            };
            moverBolaEnergia.Start();

            Timer moverBolaEnergia2 = new Timer();
            moverBolaEnergia2.Interval = 20;
            moverBolaEnergia2.Tick += (s2, args2) =>
            {
                if (Bolas_Energia2.Bottom >= ClientSize.Height)
                {
                    moverBolaEnergia2.Stop();
                    Controls.Remove(Bolas_Energia2);
                    Bolas_Energia2.Dispose();
                }
                else
                {
                    Bolas_Energia2.Top += 10;

                    if (Bolas_Energia2.Bounds.IntersectsWith(Red_Ball.Bounds))
                    {
                        Puntos += 1;
                        Puntos_Obtenidos.Text = "Puntos: " + Puntos.ToString();
                        soundPlayer.Play();
                        moverBolaEnergia2.Stop();
                        Controls.Remove(Bolas_Energia2);
                        Bolas_Energia2.Dispose();

                    }
                }
            };
            moverBolaEnergia2.Start();
            }


            private void DescensoReina()
            {
            int posYFinalReina = 700; // Posición vertical específica en el formulario
            int posXReina = Red_Ball.Left + (Red_Ball.Width - Reyna_Ball.Width) / 2; // Posición horizontal centrada en Red_Ball

            Timer descensoReina = new Timer();
            descensoReina.Interval = 20; // Intervalo de tiempo para el descenso 
            descensoReina.Tick += (s, args) =>
            {
                // Mover la imagen de la reina hacia abajo y centrarla en la posición de Red_Ball
                if (Reyna_Ball.Top < posYFinalReina)
                {
                    Reyna_Ball.Top += 5; // Cantidad de desplazamiento hacia abajo 
                }
                else
                {
                    // Detener el Timer cuando la reina alcanza la posición final
                    descensoReina.Stop();
                }
            };
            descensoReina.Start();

            Reyna_Ball.Location = new Point(posXReina, -Reyna_Ball.Height); // Iniciar en la posicion de Red Ball

        }







        private void Ball_Azul_Personaje_Tick(object sender, EventArgs e)
        {
            Direccion_Ball_Azul += Velocidad_Azul * Direccion_Movimiento_Azul;

            // Verifica si la imagen se ha movido fuera del PictureBox
            if (Direccion_Ball_Azul >= Ball_Azul.Parent.Width - Ball_Azul.Width)
            {
                Direccion_Movimiento_Azul = -1;
            }

            else if (Direccion_Ball_Azul <= 0)
            {
                Direccion_Movimiento_Azul = 1;
            }

            // Actualiza la posición de la imagen
            Ball_Azul.Location = new Point((int)Direccion_Ball_Azul, Ball_Azul.Location.Y);

        }


        private int Direccion_Ball_Verde = 0;
        private int Velocidad_Verde = 9;
        private int Direccion_Movimiento_Verde = 1;


        private void Iniciar_Ball_Verde()
        {
            Timer Ball_Verde_Personaje = new Timer();
            Ball_Verde_Personaje.Interval = 1;
            Ball_Verde_Personaje.Tick += Ball_Verde_Personaje_Tick;
            Ball_Verde_Personaje.Start();
        }

      

        private void Ball_Verde_Personaje_Tick(object sender, EventArgs e)
        {
            Direccion_Ball_Verde += Velocidad_Verde * Direccion_Movimiento_Verde;

            // Verifica si la imagen se ha movido fuera del PictureBox
            if (Direccion_Ball_Verde >= Ball_Verde.Parent.Width - Ball_Verde.Width)
            {
                Direccion_Movimiento_Verde = -1;
            }

            else if (Direccion_Ball_Verde <= 0)
            {
                Direccion_Movimiento_Verde = 1;
            }

            // Actualiza la posición de la imagen
            Ball_Verde.Location = new Point((int)Direccion_Ball_Verde, Ball_Verde.Location.Y);





        }



      


        private int Direccion_Ball_Reyna = 0;
        private int Velocidad_Reyna = 2;
        private int Direccion_Movimiento_Reyna = 1;
        private bool aplastandoReina = false;
        private Timer aplastaReinaTimer = new Timer();
        private Timer moverReinaTimer = new Timer();
        private int aplastaDuration = 2000;
        private int desplazamientoPinchos = 0;
        private int velocidadDesplazamientoPinchos = 2;
        private int velocidadReinaAplastada = 1; // Velocidad de movimiento de la reina durante el aplastamiento 

        public Timer Reyna { get; private set; }

        private void Iniciar_Reyna()
        {
            Timer Reyna = new Timer();
            Reyna.Interval = 1;
            Reyna.Tick += Reyna_Tick;
            Reyna.Start();

            // Inicializa el timer para mover a la reina mientras está siendo aplastada
            moverReinaTimer.Interval = 1;
            moverReinaTimer.Tick += MoverReinaTimer_Tick;
            moverReinaTimer.Start();
        }

        private void Reyna_Tick(object sender, EventArgs e)
        {
            // Verifica si la imagen ha alcanzado el límite izquierdo de la barrera1
            if (Direccion_Ball_Reyna <= Barrera1.Right)
            {
                Direccion_Movimiento_Reyna = 1; // Cambia la dirección para que la reina se mueva hacia la derecha
            }
            // Verifica si la imagen ha alcanzado el límite derecho de la barrera2
            else if (Direccion_Ball_Reyna + Reyna_Ball.Width >= Barrera2.Left)
            {
                Direccion_Movimiento_Reyna = -1; // Cambia la dirección para que la reina se mueva hacia la izquierda
            }

            // Limita la posición de la imagen dentro del área delimitada por las barreras
            if (Direccion_Ball_Reyna < Barrera1.Right)
            {
                Direccion_Ball_Reyna = Barrera1.Right; // Establece la posición mínima dentro de la barrera1
            }
            else if (Direccion_Ball_Reyna + Reyna_Ball.Width > Barrera2.Left)
            {
                Direccion_Ball_Reyna = Barrera2.Left - Reyna_Ball.Width; // Establece la posición máxima dentro de la barrera2
            }

            // Actualiza la posición de la imagen
            Reyna_Ball.Location = new Point((int)Direccion_Ball_Reyna, Reyna_Ball.Location.Y);

            // Verifica si la reina está en los límites de las barreras y no está siendo aplastada actualmente
            if (Direccion_Ball_Reyna == Barrera1.Right && !aplastandoReina)
            {
                aplastandoReina = true; // Comienza a aplastar la reina

                // Detiene el timer Reyna para evitar que la reina siga moviéndose
                ((Timer)sender).Stop();

                // Inicia el timer de aplastamiento de la reina
                aplastaReinaTimer.Interval = aplastaDuration;
                aplastaReinaTimer.Tick += AplastaReinaTimer_Tick;
            }
        }

        private void AplastaReinaTimer_Tick(object sender, EventArgs e)
        {
            // Detiene el timer de aplastamiento de la reina
            aplastaReinaTimer.Stop();

            // Mueve hacia abajo los PictureBoxes "PinchosAbajo1" y "PinchosAbajo2" lentamente
            Timer desplazamientoPinchosTimer = new Timer();
            desplazamientoPinchosTimer.Interval = 50; // Intervalo de tiempo para el desplazamiento 
            desplazamientoPinchosTimer.Tick += (s, args) =>
            {
                if (desplazamientoPinchos >= 50) // Ajusta el valor límite para determinar cuánto desplazamiento deseas
                {
                    // Detiene el desplazamiento cuando se alcanza el límite
                    desplazamientoPinchosTimer.Stop();

                    // Restablece las posiciones de los PictureBoxes "PinchosAbajo1" y "PinchosAbajo2"
                    PinchosAbajo1.Top = Barrera1.Bottom;
                    PinchosAbajo2.Top = Barrera2.Bottom;

                    // Restablece la variable de aplastandoReina a false
                    aplastandoReina = false;
                    Reyna_Ball.Image = Properties.Resources.ExplosionReyna; 

                }
                else
                {
                    // Desplaza lentamente los PictureBoxes hacia abajo
                    PinchosAbajo1.Top += velocidadDesplazamientoPinchos;
                    PinchosAbajo2.Top += velocidadDesplazamientoPinchos;
                    desplazamientoPinchos += velocidadDesplazamientoPinchos;
                }
            };
            desplazamientoPinchosTimer.Start();
        }

        private void MoverReinaTimer_Tick(object sender, EventArgs e)
        {
            // Verifica si la reina está siendo aplastada actualmente
            if (aplastandoReina)
            {
                // Mueve a la reina mientras está siendo aplastada 
                Direccion_Ball_Reyna += velocidadReinaAplastada * Direccion_Movimiento_Reyna;

                // Limita la posición de la reina para que no se salga de las barreras mientras es aplastada
                if (Direccion_Ball_Reyna < Barrera1.Right)
                {
                    Direccion_Ball_Reyna = Barrera1.Right;
                }
                else if (Direccion_Ball_Reyna + Reyna_Ball.Width > Barrera2.Left)
                {
                    Direccion_Ball_Reyna = Barrera2.Left - Reyna_Ball.Width;
                }

                // Actualiza la posición de la reina
                Reyna_Ball.Location = new Point((int)Direccion_Ball_Reyna, Reyna_Ball.Location.Y);
            }
        }

        

        private void Reiniciar_Click(object sender, EventArgs e)
        {
            Application.Restart();

        }
    }
}
