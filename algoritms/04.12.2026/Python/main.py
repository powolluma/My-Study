import sys
import os
import random

from PyQt5 import QtWidgets, uic
from PyQt5.QtCore import QTimer

HISTORY_FILE = "memory_history.txt"
SIZE = 4              # поле 4x4
TOTAL_PAIRS = 8       # 8 пар
MAX_MOVES = 20        # максимум ходов
MAX_HISTORY = 5       # сколько результатов хранить


class MainWindow(QtWidgets.QMainWindow):
    def __init__(self):
        super().__init__()
        uic.loadUi("game.ui", self)

        self.buttons = {}      # кнопка
        self.values = {}       # значение карточки
        self.found = set()     # найденные карточки
        self.history = []      # история игр

        self.create_cards()
        self.load_history()

        self.pushButtonNewGame.clicked.connect(self.new_game)
        self.new_game()

    # Задание 1
    def create_cards(self):
        for r in range(SIZE):
            for c in range(SIZE):
                btn = QtWidgets.QPushButton("")
                btn.setMinimumSize(70, 70)
                btn.setStyleSheet("font-size: 22px;")
                btn.clicked.connect(lambda _, rr=r, cc=c: self.card_clicked(rr, cc))
                self.gridLayoutCards.addWidget(btn, r, c)
                self.buttons[(r, c)] = btn

    # Задание 2
    def new_game(self):
        numbers = list(range(1, TOTAL_PAIRS + 1)) * 2
        random.shuffle(numbers)

        i = 0
        for r in range(SIZE):
            for c in range(SIZE):
                self.values[(r, c)] = numbers[i]
                i += 1
                self.buttons[(r, c)].setText("")
                self.buttons[(r, c)].setEnabled(True)

        self.found = set()
        self.first = None
        self.second = None
        self.moves = 0
        self.pairs = 0
        self.waiting = False
        self.finished = False

        self.update_labels()
        self.labelStatus.setText("Игра началась")

    def update_labels(self):
        self.labelMoves.setText("Ходов: " + str(self.moves))
        self.labelPairs.setText("Пары: " + str(self.pairs) + " из " + str(TOTAL_PAIRS))

    # Задание 3
    def card_clicked(self, r, c):
        if self.finished or self.waiting:
            return
        if (r, c) in self.found:
            return
        if self.first == (r, c):
            return

        self.buttons[(r, c)].setText(str(self.values[(r, c)]))

        if self.first is None:
            self.first = (r, c)
            return

        self.second = (r, c)
        self.moves += 1

        if self.values[self.first] == self.values[self.second]:
            self.found.add(self.first)
            self.found.add(self.second)
            self.pairs += 1
            self.first = None
            self.second = None
            self.labelStatus.setText("Найдена пара!")
        else:
            self.waiting = True
            self.labelStatus.setText("Не совпало")
            # Задание 4
            QTimer.singleShot(800, self.hide_cards)

        self.update_labels()
        self.check_result()

    def hide_cards(self):
        self.buttons[self.first].setText("")
        self.buttons[self.second].setText("")
        self.first = None
        self.second = None
        self.waiting = False

    # Задание 5
    def check_result(self):
        if self.pairs == TOTAL_PAIRS:
            self.finish_game("Победа!", "Победа")
        elif self.moves >= MAX_MOVES:
            self.finish_game("Проигрыш: ходы закончились", "Проигрыш")

    def finish_game(self, status, result):
        self.finished = True
        self.labelStatus.setText(status)
        self.add_history(result + ", ходов: " + str(self.moves))

    # Задание 6
    def add_history(self, line):
        self.history.append(line)
        self.history = self.history[-MAX_HISTORY:]
        self.show_history()
        self.save_history()

    def show_history(self):
        self.listWidgetHistory.clear()
        for line in self.history:
            self.listWidgetHistory.addItem(line)

    def save_history(self):
        with open(HISTORY_FILE, "w", encoding="utf-8") as f:
            for line in self.history:
                f.write(line + "\n")

    def load_history(self):
        if os.path.exists(HISTORY_FILE):
            with open(HISTORY_FILE, encoding="utf-8") as f:
                lines = [x.strip() for x in f.readlines() if x.strip()]
            self.history = lines[-MAX_HISTORY:]
            self.show_history()

    # Задание 7
    def closeEvent(self, event):
        if not self.finished and self.moves > 0:
            answer = QtWidgets.QMessageBox.question(
                self, "Выход", "Игра не завершена. Выйти?",
                QtWidgets.QMessageBox.Yes | QtWidgets.QMessageBox.No)
            if answer == QtWidgets.QMessageBox.No:
                event.ignore()
                return
        event.accept()


if __name__ == "__main__":
    app = QtWidgets.QApplication(sys.argv)
    window = MainWindow()
    window.show()
    sys.exit(app.exec_())
