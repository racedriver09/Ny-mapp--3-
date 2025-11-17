// See https://aka.ms/new-console-template for more information
using Raylib_cs;
using System.Net.Quic;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

int screen_width = 800;
int screen_hight = 600;
Raylib.InitWindow(screen_width, screen_hight, "GRAFIK");
Raylib.SetTargetFPS(60);
  Vector2 Pos = new Vector2(0, 0);
    Vector2 move = new Vector2(0, 0);
    Vector2 size = new Vector2(30, 30);
Vector2 Ground_Check_pos = new Vector2(0, 0);
    float side_speed = 1;
    float acceleration = 1;
    float jump_force = 4;
   float  top_speed = 10;
     float  negativ_top_speed = -3;
bool ground_Check = true;
bool moving = false;
float fluder_Jumps = 20;
float deacelaration = 1;
    

while (!Raylib.WindowShouldClose())
{



    move.Y++;
   if ((Pos.X + size.X) >= screen_width|| (Pos.X + size.X) <= (screen_width - 770))
    {
        move.X = 0;
    }
    if ((Pos.Y + size.Y) >= (screen_hight - 10))
    {
        move.Y = 0;
    }

    if (Raylib.IsKeyDown(KeyboardKey.Right))
    {

        side_speed = side_speed + acceleration;
        move.X = side_speed;
        moving = true;
        if (move.X >= top_speed)
        {
            move.X = 10;
        }
    }
    if (move.X > 0)
    {
       
         
                move.X = move.X - deacelaration;
            
        

    }
    if (Raylib.IsKeyDown(KeyboardKey.Left))
    {
        move.X = move.X - side_speed;
        moving = true;
        if (move.X <= negativ_top_speed)
        {
            move.X = -10;
        }
       
    }
   
  if (move.X < -0.25)
        {
            move.X = move.X + deacelaration;
       }
    Ground_Check_pos.X = Pos.X;
    Ground_Check_pos.Y = Pos.Y + 100;

        if (Raylib.IsKeyDown(KeyboardKey.Space) && Ground_Check_pos.Y >= screen_hight)
    {
        move.Y = move.Y - jump_force;
    }

    if (Raylib.IsKeyPressed(KeyboardKey.A) && Ground_Check_pos.Y <= screen_hight)
    {
        move.Y = move.Y - fluder_Jumps;
    }
    Pos += move;

    if (Ground_Check_pos.Y >= screen_hight)
    {
        ground_Check = true;
    }
    else
    {
        ground_Check = false;
    }
    
    
    
    Raylib.BeginDrawing();
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Raylib.DrawRectangleV(Pos, size, Color.White);
    Raylib.DrawCircleV(Ground_Check_pos, 50, Color.Gray);
    Raylib.EndDrawing();


}

