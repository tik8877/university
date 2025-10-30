import socket

def check_port(host, port):
    try:
        with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
            s.settimeout(2)
            return s.connect_ex((host, port)) == 0
    except:
        return False

if check_port('localhost', 5432):
    print("Порт 5432 открыт")
else:
    print("Порт 5432 закрыт или недоступен")