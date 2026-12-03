# Listas de Compras: maestro-detalle con .NET MAUI y SQLite

App móvil hecha con **.NET MAUI (.NET 10)**. Implementa un **maestro-detalle** sobre una base de datos local **SQLite** con dos tablas relacionadas:

- **Listas** (maestro): nombre, tipo de lista, presupuesto máximo y fecha.
- **Productos** (detalle): nombre, cantidad, precio, prioridad y un check de comprado. Cada producto pertenece a una lista por `ListaId`.

## Funcionalidades

- Crear, editar y eliminar listas y productos. Al borrar una lista también se borran sus productos.
- **Check de comprado**: se guarda al instante; el producto aparece tachado y se actualizan los totales *Comprado*, *Pendiente* y *Total*.
- **Presupuesto máximo** con una barra de progreso que pasa de 🟢 verde a 🟡 amarillo y a 🔴 rojo según lo que suman los productos.
- **Tipo de lista** (Supermercado, Farmacia, Ferretería, Fiesta, Mascotas u Otro). Según el tipo, la app sugiere categorías y productos comunes.
- **Prioridad** de cada producto: 🚨 *Imprescindible*, 🏷️ *Si hay oferta* o 🍫 *Capricho*.
- Si te pasas del presupuesto, la app **te sugiere quitar los "Capricho"** e indica cuánto ahorrarías.

## Tecnologías

| Elemento | Versión |
|---|---|
| .NET SDK | 10.0 |
| .NET MAUI | Workload de .NET 10 |
| sqlite-net-pcl | 1.9.172 |
| SQLitePCLRaw.bundle_green | 2.1.10 |
| Android mínimo | 5.0 (API 21) |

La base de datos se guarda en el dispositivo como `listas_compras.db`, dentro de `FileSystem.AppDataDirectory`. Se crea sola la primera vez que se abre la app, así que no hay que configurar nada.

## Estructura

```
PruebaPrimerParcialMobile.sln
PruebaPrimerParcialMobile/
├── Models/        Lista, Producto (tablas), TipoLista, Prioridad (enums)
├── Services/      DatabaseService (SQLite y CRUD), CatalogoSugerencias
├── Helpers/       PresupuestoHelper (color de la barra), Numeros
├── Views/         ListasPage (maestro), ListaDetallePage (detalle),
│                  ListaFormPage, ProductoFormPage
├── Platforms/     Código específico de Android, iOS, Windows y Mac
└── MauiProgram.cs Registro de servicios
```

---

## Cómo ejecutar el proyecto

Primero clona el repositorio:

```bash
git clone https://github.com/TeboDev/PruebaPrimerParcialMaestro-Detalle
cd PruebaPrimerParcialMobile
```

### Opción A: Windows con Visual Studio Community

**1. Instalar Visual Studio**

1. Descarga **Visual Studio 2026 Community** (versión 18 o superior). Visual Studio 2022 **no** es compatible con .NET 10.
2. En el instalador marca la carga de trabajo **"Desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET"** (.NET MAUI).
   Esta carga ya incluye el SDK de .NET 10, el SDK de Android, el JDK y el emulador.

**2. Abrir y ejecutar**

1. Abre `PruebaPrimerParcialMobile.sln`.
2. Espera a que termine la restauración de paquetes NuGet (barra de estado abajo).
3. En la barra de herramientas, despliega el botón de ejecución (▶) y elige el destino:
   - **Android Emulators → crear o elegir un emulador**. Si no tienes uno, ve a *Herramientas → Android → Administrador de dispositivos Android → Nuevo*. Por ejemplo, un *Pixel* con la última API x86_64.
   - O **Windows Machine**, para ejecutarla como aplicación de escritorio de Windows.
4. Pulsa ▶ (F5).

> En un celular Android real: activa *Opciones de desarrollador → Depuración USB*, conéctalo por USB y elígelo en la lista de destinos.

### Opción B: Linux con JetBrains Rider

En Linux, MAUI solo puede compilar para **Android**. El proyecto ya está configurado para eso.

**1. Instalar el SDK de .NET 10**

Con el script oficial:

```bash
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 10.0
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
echo 'export PATH=$HOME/.dotnet:$HOME/.dotnet/tools:$PATH' >> ~/.bashrc
source ~/.bashrc
dotnet --list-sdks          # debe mostrar 10.0.x
```

O con el gestor de paquetes de tu distribución, por ejemplo `sudo dnf install dotnet-sdk-10.0` o `sudo apt install dotnet-sdk-10.0`.

**2. Instalar el workload de MAUI para Android**

```bash
dotnet workload install maui-android
```

> Si instalaste .NET con el script en tu carpeta personal, no hace falta `sudo`. Si lo instalaste con el gestor de paquetes, usa `sudo dotnet workload install maui-android`.

**3. Instalar el SDK de Android y el JDK**

La forma más sencilla es dejar que .NET los descargue:

```bash
cd PruebaPrimerParcialMobile
dotnet build -t:InstallAndroidDependencies -f net10.0-android \
  "-p:AndroidSdkDirectory=$HOME/Android/Sdk" \
  "-p:JavaSdkDirectory=$HOME/.jdks/microsoft-jdk-17" \
  "-p:AcceptAndroidSDKLicenses=True"
```

También puedes instalar el SDK de Android desde **Android Studio** (*SDK Manager*). Usa un **JDK 17**, por ejemplo Microsoft OpenJDK 17.

Después, en **Rider** ve a *Settings → Build, Execution, Deployment → Android* y comprueba que:
- **Android SDK location** apunte a `~/Android/Sdk`.
- **Java SDK location** apunte al JDK 17.

**4. Crear un emulador**

En Rider: *Tools → Android → Device Manager → Create Device*. Elige una imagen **x86_64** (por ejemplo, Pixel con la última API) y arráncalo.

Para que el emulador vaya rápido necesitas **KVM**:

```bash
ls /dev/kvm                       # debe existir
sudo usermod -aG kvm $USER        # luego cierra sesión y vuelve a entrar
```

**5. Abrir y ejecutar**

1. Abre `PruebaPrimerParcialMobile.sln` en Rider.
2. Espera a que restaure los paquetes NuGet.
3. Arriba a la derecha, elige la configuración **PruebaPrimerParcialMobile (Android)** y el emulador o dispositivo.
4. Pulsa ▶ **Run**.

### Opción C: Desde la terminal (Windows o Linux)

Con el emulador ya abierto, o un celular conectado (compruébalo con `adb devices`):

```bash
cd PruebaPrimerParcialMobile
dotnet build -t:Run -f net10.0-android
```

En Windows, para ejecutarla como aplicación de escritorio:

```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```

---

## Problemas frecuentes

| Problema | Solución |
|---|---|
| `NETSDK1147: To build this project, the following workloads must be installed: maui-android` | Ejecuta `dotnet workload install maui-android`, o en Windows instala la carga de trabajo MAUI desde el instalador de Visual Studio. |
| `NETSDK1045: The current .NET SDK does not support targeting .NET 10.0` | Instala el SDK de .NET 10. En Windows, actualiza a Visual Studio 2026. |
| `XA5300: The Android SDK directory could not be found` o el JDK no se encuentra | Configura las rutas del Android SDK y del JDK 17 en el IDE, o ejecuta el paso 3 de la opción B. |
| La app se cierra al abrir con `No assemblies found ... Fast Deployment` en el logcat | Pasa si se borraron los datos de la app (`adb shell pm clear ...`) estando en Debug. Vuelve a ejecutar desde el IDE, o instala con `dotnet build -t:Install -f net10.0-android -p:EmbedAssembliesIntoApk=true`. |
| El emulador va muy lento o no arranca en Linux | Comprueba que existe `/dev/kvm` y que tu usuario está en el grupo `kvm`. |
| Aviso `NU1903` sobre `SQLitePCLRaw.lib.e_sqlite3.android` | Es un aviso de seguridad de NuGet sobre la versión nativa de SQLite. No impide compilar ni ejecutar. |
| Quiero empezar con la base de datos vacía | Desinstala la app del emulador o celular y vuelve a ejecutarla. |

## Autor

**Christopher Carrion**: Aplicaciones Móviles, Prueba del Primer Parcial.
