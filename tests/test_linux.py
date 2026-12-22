import sys
import unittest
from pathlib import Path
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "linux"))
import timer


class LinuxTest(unittest.TestCase):
    def test_args(self):
        for minutes in ("0", "-2", "5256001", "1.2", "5m", ""):
            with self.assertRaises(ValueError):
                timer.minutes(minutes)
        self.assertEqual(timer.minutes("5256000"), 5256000)

    @patch("timer.subprocess.run")
    def test_invalid_commands(self, run):
        import contextlib
        import io
        for args in (["--c"], ["--cancel", "5"], ["0"], ["--dry-run"], ["5", "10"]):
            with contextlib.redirect_stderr(io.StringIO()), self.assertRaises(SystemExit) as error:
                timer.main(args)
            self.assertEqual(error.exception.code, 2)
        run.assert_not_called()

    @patch("timer.subprocess.run")
    def test_cli(self, run):
        run.return_value.returncode = 0
        self.assertEqual(timer.main(["--dry-run", "30"]), 0)
        run.assert_not_called()
        self.assertEqual(timer.main(["--en", "30"]), 0)
        self.assertEqual(run.call_args.args[0][1:], ["-P", "+30"])
        self.assertEqual(timer.main(["--cancel"]), 0)
        self.assertEqual(run.call_args.args[0][1:], ["-c"])
        run.side_effect = PermissionError("denied")
        self.assertEqual(timer.main(["5"]), 1)

    @patch("timer.subprocess.run")
    def test_window(self, run):
        import tkinter as tk
        root = tk.Tk()
        self.addCleanup(root.destroy)
        ui = timer.Window(root, False, False)
        ui.language.invoke()
        self.assertEqual(root.title(), "Shutdown Timer")
        ui.theme.invoke()
        self.assertTrue(ui.light)
        run.return_value.returncode = 0
        ui.start.invoke()
        self.assertEqual(run.call_args.args[0][1:], ["-P", "+30"])
        self.assertIsNotNone(ui.deadline)
        run.side_effect = PermissionError("denied")
        ui.cancel.invoke()
        self.assertIsNotNone(ui.deadline)
        run.side_effect = None
        ui.cancel.invoke()
        self.assertIsNone(ui.deadline)


if __name__ == "__main__":
    unittest.main()
