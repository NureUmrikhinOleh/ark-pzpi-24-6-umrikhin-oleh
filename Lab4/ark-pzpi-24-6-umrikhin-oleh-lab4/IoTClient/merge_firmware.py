# Після збірки об'єднує завантажувач, таблицю розділів і програму в один образ флеш-пам'яті.
#
# Wokwi завантажує окремий firmware.bin зі стандартною таблицею розділів (1,25 МБ під програму),
# а прошивка з Wi-Fi, TLS і BLE більша. Об'єднаний образ містить власну таблицю huge_app.csv.

Import("env")


def merge_firmware(source, target, env):
    images = []
    for offset, image in env.get("FLASH_EXTRA_IMAGES", []):
        images += [offset, env.subst(image)]
    images += [env.subst("$ESP32_APP_OFFSET"), env.subst("$BUILD_DIR/${PROGNAME}.bin")]

    command = [
        env.subst("$OBJCOPY"),
        "--chip", "esp32",
        "merge-bin",
        "-o", env.subst("$BUILD_DIR/firmware-merged.bin"),
        "--flash-mode", "dio",
        "--flash-size", "4MB",
    ] + images

    env.Execute(" ".join('"{}"'.format(part) for part in command))


env.AddPostAction("$BUILD_DIR/${PROGNAME}.bin", merge_firmware)
