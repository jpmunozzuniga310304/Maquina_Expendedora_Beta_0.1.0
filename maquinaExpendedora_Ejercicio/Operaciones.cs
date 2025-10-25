using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maquinaExpendedora_Ejercicio
{
    internal class Operaciones
    {
     
        public static Queue<int>[,] cola = new Queue<int>[4, 4];

        Dictionary<string, int> productos = new Dictionary<string, int>()
        {
            {"A0", 00 },
            {"A1", 01 },
            {"A2", 02 },
            {"A3", 03 },
            {"B0", 04 },
            {"B1", 05 },
            {"B2", 06 },
            {"B3", 07 },
            {"C1", 08 },
            {"C2", 09 },
            {"C3", 10 },
            {"C4", 11 },
            {"D0", 12 },
            {"D1", 13 },
            {"D2", 14 },
            {"D3", 15 },
        };

        public Operaciones()
        {
            for (int i = 0; i < 4; i++) // for filas
            {
                for (int j = 0; j < 4; j++)
                {
                    cola[i, j] = new Queue<int>();
                }
            }
        }

        public static string buscarProducto(string codigo) // A0, A1, A2, A3
        {
            string respuesta = string.Empty;
            switch (codigo)
            {
                case "A1":
                    cola[0,0].Enqueue(1);
                    respuesta = $"Producto 1: {cola[0, 0].Count()}";
                    break;
                case "A2":
                    cola[0,1].Enqueue(1);
                    respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    break;
                case "A3":
                    cola[0,2].Enqueue(1);
                    respuesta = $"Producto 3: {cola[0, 2].Count()}";
                    break;
                case "A4":
                    cola[0,3].Enqueue(1);
                    respuesta = $"Producto 4: {cola[0, 3].Count()}";
                    break;
                case "B1":
                    cola[1,0].Enqueue(1);
                    respuesta = $"Producto 5: {cola[1, 0].Count()}";
                    break;
                case "B2":
                    cola[1,1].Enqueue(1);
                    respuesta = $"Producto 6: {cola[1, 1].Count()}";
                    break;
                case "B3":
                    cola[1,2].Enqueue(1);
                    respuesta = $"Producto 7: {cola[1, 2].Count()}";
                    break;
                case "B4":
                    cola[1,3].Enqueue(1);
                    respuesta = $"Producto 8: {cola[1, 3].Count()}";
                    break;
                case "C1":
                    cola[2,0].Enqueue(1);
                    respuesta = $"Producto 9: {cola[2, 0].Count()}";
                    break;
                case "C2":
                    cola[2,1].Enqueue(1);
                    respuesta = $"Producto 10: {cola[2, 1].Count()}";
                    break;
                case "C3":
                    cola[2,2].Enqueue(1);
                    respuesta = $"Producto 11: {cola[2, 2].Count()}";
                    break;
                case "C4":
                    cola[2,3].Enqueue(1);
                    respuesta = $"Producto 12: {cola[2, 3].Count()}";
                    break;
                case "D1":
                    cola[3,0].Enqueue(1);
                    respuesta = $"Producto 13: {cola[3, 0].Count()}";
                    break;
                case "D2":
                    cola[3,1].Enqueue(1);
                    respuesta = $"Producto 14: {cola[3, 1].Count()}";
                    break;
                case "D3":
                    cola[3,2].Enqueue(1);
                    respuesta = $"Producto 15: {cola[3, 2].Count()}";
                    break;
                case "D4":
                    cola[3,3].Enqueue(1);
                    respuesta = $"Producto 16: {cola[3, 3].Count()}";
                    break;
                default:
                    respuesta = "Producto no encontrado";
                    break;
            }
            return respuesta; 
        }

        public static string comprarProducto(string codigo, string precio) // A0, A1, A2, A3
        {
            string respuesta = string.Empty;
            float vuelto = 0;
            switch (codigo.ToUpper()) // convertir el codigo a mayuscula
            {
                case "A1":
                    if (cola[0, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago>=100)
                        {
                            vuelto = pago - 100;
                        } else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 0].Dequeue();
                        respuesta = $"Producto 1: {cola[0, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A2":
                    if (cola[0, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 125)
                        {
                            vuelto = pago - 125;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 1].Dequeue();
                        respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A3":
                    if (cola[0, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 150)
                        {
                            vuelto = pago - 150;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 2].Dequeue();
                        respuesta = $"Producto 3: {cola[0, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A4":
                    if (cola[0, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 175)
                        {
                            vuelto = pago - 175;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 3].Dequeue();
                        respuesta = $"Producto 4: {cola[0, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "B1":
                    if (cola[1, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 200)
                        {
                            vuelto = pago - 200;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 0].Dequeue();
                        respuesta = $"Producto 5: {cola[1, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "B2":
                    if (cola[1, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 225)
                        {
                            vuelto = pago - 225;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 1].Dequeue();
                        respuesta = $"Producto 6: {cola[1, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "B3":
                    if (cola[1, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 250)
                        {
                            vuelto = pago - 250;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 2].Dequeue();
                        respuesta = $"Producto 7: {cola[1, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "B4":
                    if (cola[1, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 275)
                        {
                            vuelto = pago - 275;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 3].Dequeue();
                        respuesta = $"Producto 8: {cola[1, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "C1":
                    if (cola[2, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 300)
                        {
                            vuelto = pago - 300;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 0].Dequeue();
                        respuesta = $"Producto 9: {cola[2, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "C2":
                    if (cola[2, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 325)
                        {
                            vuelto = pago - 325;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 1].Dequeue();
                        respuesta = $"Producto 10: {cola[2, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "C3":
                    if (cola[2, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 350)
                        {
                            vuelto = pago - 350;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 2].Dequeue();
                        respuesta = $"Producto 11: {cola[2, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "C4":
                    if (cola[2, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 375)
                        {
                            vuelto = pago - 375;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 3].Dequeue();
                        respuesta = $"Producto 12: {cola[2, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "D1":
                    if (cola[3, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 400)
                        {
                            vuelto = pago - 400;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 0].Dequeue();
                        respuesta = $"Producto 13: {cola[3, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "D2":
                    if (cola[3, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 425)
                        {
                            vuelto = pago - 425;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 1].Dequeue();
                        respuesta = $"Producto 14: {cola[3, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "D3":
                    if (cola[3, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 450)
                        {
                            vuelto = pago - 450;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 2].Dequeue();
                        respuesta = $"Producto 15: {cola[3, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "D4":
                    if (cola[3, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 475)
                        {
                            vuelto = pago - 475;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 3].Dequeue();
                        respuesta = $"Producto 16: {cola[3, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;

                default:
                    respuesta = "Producto no encontrado";
                    break;
            }
            return $"{respuesta} vuelto: {vuelto}";
        }
        public void enconlar00()
        {
            cola[0,0].Enqueue(1);
            MessageBox.Show($"Producto 1: {cola[0, 0].Count()}");
        }
        public void enconlar01()
        {
            cola[0,1].Enqueue(2);
            MessageBox.Show($"Producto 2: {cola[0, 1].Count()}");
        }

        public void enconlar02()
        {
            cola[0, 2].Enqueue(3);
            MessageBox.Show($"Producto 3: {cola[0, 3].Count()}");
        }

        public void enconlar03()
        {
            cola[0, 3].Enqueue(4);
            MessageBox.Show($"Producto 4: {cola[0, 3].Count()}");
        }
        public void enconlar04()
        {
            cola[1, 0].Enqueue(5);
            MessageBox.Show($"Producto 5: {cola[1, 0].Count()}");
        }
        public void enconlar05()
        {
            cola[1, 1].Enqueue(6);
            MessageBox.Show($"Producto 6: {cola[1, 1].Count()}");
        }

        public void enconlar06()
        {
            cola[1, 2].Enqueue(7);
            MessageBox.Show($"Producto 7: {cola[1, 2].Count()}");
        }

        public void enconlar07()
        {
            cola[1, 3].Enqueue(8);
            MessageBox.Show($"Producto 8: {cola[1, 3].Count()}");
        }

        public void enconlar08()
        {
            cola[2, 0].Enqueue(9);
            MessageBox.Show($"Producto 9: {cola[2, 0].Count()}");
        }
        public void enconlar09()
        {
            cola[2, 1].Enqueue(10);
            MessageBox.Show($"Producto 10: {cola[2, 1].Count()}");
        }
        public void enconlar10()
        {
            cola[2, 2].Enqueue(11);
            MessageBox.Show($"Producto 11: {cola[2, 2].Count()}");
        }
        public void enconlar11()
        {
            cola[2, 3].Enqueue(12);
            MessageBox.Show($"Producto 12: {cola[2, 3].Count()}");
        }
        public void enconlar12()
        {
            cola[3, 0].Enqueue(13);
            MessageBox.Show($"Producto 13: {cola[3, 0].Count()}");
        }
        public void enconlar13()
        {
            cola[3, 1].Enqueue(14);
            MessageBox.Show($"Producto 14: {cola[3, 1].Count()}");
        }
        public void enconlar14()
        {
            cola[3, 2].Enqueue(15);
            MessageBox.Show($"Producto 15: {cola[3, 2].Count()}");
        }
        public void enconlar15()
        {
            cola[3, 3].Enqueue(16);
            MessageBox.Show($"Producto 16: {cola[3, 3].Count()}");
        }

        public static string Reporte()
        {
            string mensaje = string.Empty;
            for (int i = 0; i < 4; i++) // for filas
            {
                for (int j = 0; j < 4; j++) 
                {
                    mensaje += $"Producto [{i},{j}] - Cantidad: {cola[i, j].Count()}\n";
                }
            }

            return mensaje;
        }
    }
}
