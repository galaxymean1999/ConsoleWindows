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

		foreach (Window win in windows) {
			win.ShowWindow();
		}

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

		if (Console.KeyAvailable) {
			switch (Console.ReadKey().Key) {
				case ConsoleKey.Escape:
					game.running = false;
				break;
			}
		}
	}
}