class Order:
    def __init__(self, order_id, amount):
        self.order_id = order_id
        self.amount = amount

    def describe(self):
        return f"Заказ №{self.order_id}, сумма: {self.amount} руб."


class OnlineOrder(Order):
    def __init__(self, order_id, amount, delivery_address):
        super().__init__(order_id, amount)
        self.delivery_address = delivery_address
        self.status = "создан"
        self.on_status_change = []  # обработчики

    def describe(self):  # переопределение
        return super().describe() + f", адрес: {self.delivery_address}, статус: {self.status}"

    def change_status(self, new_status):
        self.status = new_status
        for handler in self.on_status_change:
            handler(new_status)  # уведомление


logs = []


def print_status(status):
    print("Новый статус:", status)


def write_log(status):
    logs.append(f"Статус заказа изменён на '{status}'")


order = OnlineOrder(101, 2500, "ул. Ленина, 5")
print(order.describe())

order.on_status_change.append(print_status)
order.on_status_change.append(write_log)

order.change_status("оплачен")
order.change_status("отправлен")

print("Логи:")
for line in logs:
    print(line)
print(order.describe())
