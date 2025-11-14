using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;

class Program : ConsoleGameEngine {
	public Program(int screenwidth, int screenheight, int fps) : base(screenwidth, screenheight, fps) { }
	public static Program? game;

	List<Window> windows;

	int selectedWindow = 0;

	public static void Main(String[] args) {
		game = new Program(240, 62, 60);
		game.run();
	}

	public override void Draw() {
		base.Draw();
		ClearScreenBuffer();

		for (int i = 0; i < windows.Count(); i++) {
			if (i != selectedWindow) {
				windows[i].ShowWindow();
			}
		}
		windows[selectedWindow].ShowWindow();

		SwapBuffers();
	}

	public override void Load() {
		base.Load();

		windows = new List<Window>();

		windows.Add(new Window(50, 20, 20, 10, "HELLO WORLD"));
		windows.Add(new Window(70, 20, 80, 30, "Window 2"));
		windows.Add(new Window(20, 30, 200, 5, "Small Window"));
	}

	public override void Update() {
		base.Update();

		for (int i = 0; i < windows.Count; i++) {
			if (i == selectedWindow) {
				windows[i].selected = true;
			}
			else {
				windows[i].selected = false;
			}
		}
	}

	public override void KeyInput() {
		base.KeyInput();
		
		switch (Console.ReadKey(true).Key) {
			case ConsoleKey.Escape:
				game.running = false;
				break;

			case ConsoleKey.Tab:
				selectedWindow++;
				if (selectedWindow > windows.Count() - 1) {
					selectedWindow = 0;
				}
				break;

			case ConsoleKey.UpArrow:
				windows[selectedWindow].y--;
				break;
			case ConsoleKey.DownArrow:
				windows[selectedWindow].y++;
				break;
			case ConsoleKey.LeftArrow:
				windows[selectedWindow].x--;
				break;
			case ConsoleKey.RightArrow:
				windows[selectedWindow].x++;
				break;
		}
	}
}