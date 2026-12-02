class Logger:
    def log(self, message, level="INFO", *details):
        text = f"[{level}] {message}"
        if details:
            text += " | " + ", ".join(str(d) for d in details)
        print(text)


lg = Logger()
lg.log("Запуск программы")
lg.log("Мало памяти", "WARN")
lg.log("Ошибка файла", "ERROR", "data.txt", "код 2")
