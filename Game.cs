using System;
using Raylib_cs;
using System.Collections.Generic;

namespace snake_game
{
    public class Coords(int x = 0, int y = 0)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
    };

    public class Player
    {
        public int Score { get; set; } = 0;
        public int SpeedX { get; set; } = 0;
        public int SpeedY { get; set; } = 0;
        public int Size { get; set; } = 1;
        public List<Coords> Body = new List<Coords>();
    }

    public class Game
    {
        private static readonly int ScreenX = 1;
        private static readonly int ScreenY = 2;
        private static readonly int ScreenCols = 28;
        private static readonly int ScreenRows = 27;
        private static readonly int TileSize = 16;
        private static readonly Random Random = new Random();
        private static int FrameCount { get; set; } = 0;
        private static Player Player { get; } = new Player();
        private static Coords Apple { get; } = new Coords();

        private static void Keyboard()
        {
            var key = Raylib.GetKeyPressed();

            switch (key)
            {
                case (int)KeyboardKey.W:
                    if (Game.Player.SpeedY == 0)
                    {
                        Game.Player.SpeedY = -1;
                        Game.Player.SpeedX = 0; 
                    }
                    return;
                case (int)KeyboardKey.A:
                    if (Game.Player.SpeedX == 0)
                    {
                        Game.Player.SpeedX = -1;
                        Game.Player.SpeedY = 0; 
                    }
                    return;
                case (int)KeyboardKey.S:
                    if (Game.Player.SpeedY == 0)
                    {
                        Game.Player.SpeedY = 1; 
                        Game.Player.SpeedX = 0; 
                    }
                return;
                case (int)KeyboardKey.D:
                    if(Game.Player.SpeedX == 0)
                    {
                        Game.Player.SpeedX = 1; 
                        Game.Player.SpeedY = 0; 
                    }
                return;
            }
        }

        private static void Collision()
        {
            if (Game.Player.Body[0].X == Game.Apple.X && Game.Player.Body[0].Y == Game.Apple.Y)
            {
                Game.Player.Score += 10;
                Game.Player.Body.Add(new Coords(Game.Player.Body[0].X, Game.Player.Body[0].Y));
                Game.Apple.X = Game.Random.Next(0, Game.ScreenCols);
                Game.Apple.Y = Game.Random.Next(0, Game.ScreenRows);
            }
        }

        private static void Update()
        {
            if (Game.FrameCount >= 8)
            {                
                Game.Collision();

                for (int index = Game.Player.Body.Count - 1; index > 0; index--)
                {
                    Game.Player.Body[index].X = Game.Player.Body[index - 1].X;
                    Game.Player.Body[index].Y = Game.Player.Body[index - 1].Y;
                }

                Game.Player.Body[0].X += Game.Player.SpeedX;
                Game.Player.Body[0].Y += Game.Player.SpeedY;

                if (Game.Player.Body[0].X + Game.ScreenX < Game.ScreenX) Game.Player.Body[0].X = Game.ScreenCols - 1;
                if (Game.Player.Body[0].Y + Game.ScreenY < Game.ScreenY) Game.Player.Body[0].Y = Game.ScreenRows - 1;

                if (Game.Player.Body[0].X > Game.ScreenCols - Game.ScreenX) Game.Player.Body[0].X = Game.ScreenX - 1;
                if (Game.Player.Body[0].Y >= Game.ScreenRows) Game.Player.Body[0].Y = Game.ScreenY - 2;
                Game.FrameCount = 0;
            }
            Game.FrameCount++;
        }

        private static void Render()
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            Raylib.DrawRectangleLines(Game.ScreenX * Game.TileSize, Game.ScreenY * Game.TileSize, Game.ScreenCols * Game.TileSize, Game.ScreenRows * Game.TileSize, Color.White);

            //Desenhando a maça
            Raylib.DrawRectangle((Game.Apple.X + Game.ScreenX) * Game.TileSize, (Game.Apple.Y + Game.ScreenY) * Game.TileSize, Game.TileSize, Game.TileSize, Color.Red);

            //Desenahdno jogador
            foreach (Coords playerBody in Game.Player.Body)
                Raylib.DrawRectangle((playerBody.X + Game.ScreenX) * Game.TileSize, (playerBody.Y + Game.ScreenY) * Game.TileSize, Game.TileSize, Game.TileSize, Color.SkyBlue);

            Raylib.DrawText($"Score {Game.Player.Score}", 16, 16, 16, Color.White);
            Raylib.EndDrawing();
        }

        public static void Start()
        {
            //COnfigurando a janela de exibição
            Raylib.InitWindow(480, 480, "Snake Game");
            Raylib.SetTargetFPS(60);

            //Definindo primeira cordenada da maça.
            Game.Apple.X = Game.Random.Next(Game.ScreenX, Game.ScreenCols);
            Game.Apple.Y = Game.Random.Next(Game.ScreenY, Game.ScreenRows);
            
            Game.Player.SpeedX = 1;
            Game.Player.Body.Add(new Coords(3, 3));
            Game.Player.Body.Add(new Coords(3, 3));
            Game.Player.Body.Add(new Coords(3, 3));

            while(!Raylib.WindowShouldClose())
            {
                Game.Keyboard();
                Game.Update();
                Game.Render();
            }
        }
    }
}