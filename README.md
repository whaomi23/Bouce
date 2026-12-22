# Bouce

![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=.net&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)
![UI](https://img.shields.io/badge/UI-Windows%20Forms-512BD4)

**Bouce** es un juego arcade de escritorio desarrollado con C# y Windows Forms. Mueve la bola roja, esquiva los proyectiles enemigos y recoge las bolas de energía para alcanzar la puntuación objetivo.

## Vista general

- Movimiento lateral con el teclado.
- Enemigo central que se desplaza por el escenario.
- Proyectiles de fuego con detección de colisiones.
- Bolas de energía azules y verdes que otorgan puntos.
- Sistema de victoria al alcanzar 100 puntos.
- Pantalla de Game Over al agotar la puntuación.
- Animaciones, efectos visuales y sonidos integrados.

## Personajes y elementos

| Elemento | Vista previa |
|---|---|
| Personaje rojo | <img src="Bouce/Resources/Pelota_Roja.png" width="110" alt="Personaje rojo"> |
| Bola azul | <img src="Bouce/Resources/Blue_Ball-removebg-preview.png" width="110" alt="Bola azul"> |
| Bola verde | <img src="Bouce/Resources/Green_Ball-removebg-preview.png" width="110" alt="Bola verde"> |
| Enemigo negro | <img src="Bouce/Resources/Black_Enemigo.png" width="110" alt="Enemigo negro"> |
| Reina | <img src="Bouce/Resources/Reyna.png" width="110" alt="Reina"> |
| Reyna derrotada | <img src="Bouce/Resources/Enemigo_Muerto.png" width="110" alt="Reyna derrotada"> |
| Bola de fuego azul | <img src="Bouce/Resources/Bola_EneAzul.png" width="110" alt="Bola de fuego azul"> |
| Bola de llamas | <img src="Bouce/Resources/bola_fuego.png" width="110" alt="Bola de llamas"> |
| Bola de energía | <img src="Bouce/Resources/Energia%20bola.png" width="110" alt="Bola de energía"> |
| Castillo | <img src="Bouce/Resources/Castillo-removebg-preview.png" width="110" alt="Castillo"> |
| Barreras | <img src="Bouce/Resources/Barreras.png" width="110" alt="Barreras"> |
| Pinchos | <img src="Bouce/Resources/Pinchoss.png" width="110" alt="Pinchos"> |
| Bloque | <img src="Bouce/Resources/Bloque.png" width="110" alt="Bloque"> |

## Jugabilidad

| Acción | Control |
|---|---|
| Mover hacia la izquierda | `A` |
| Mover hacia la derecha | `D` |

1. Recoge bolas de energía para sumar puntos.
2. Evita los proyectiles de fuego lanzados por el enemigo.
3. Cada impacto enemigo resta hasta 10 puntos.
4. Al alcanzar 100 puntos, el juego muestra la pantalla de victoria.
5. Si la puntuación llega a cero, aparece la pantalla de Game Over.

## Arquitectura del proyecto

```text
Bouce/
├── Bouce.sln                 # Solución de Visual Studio
└── Bouce/
    ├── Bouce.csproj          # Proyecto .NET Framework 4.7.2
    ├── Form1.cs              # Lógica principal y bucles del juego
    ├── Form1.Designer.cs     # Diseño generado del formulario
    ├── Program.cs            # Punto de entrada de la aplicación
    ├── Properties/           # Metadatos y recursos del ensamblado
    └── Resources/            # Imágenes, GIFs y efectos de sonido
```

## Requisitos

- Windows 10 o superior.
- Visual Studio 2017 o superior con la carga de trabajo **Desarrollo de escritorio con .NET**.
- .NET Framework Developer Pack 4.7.2.
- NuGet con restauración de paquetes habilitada.

## Instalación y ejecución

### Desde Visual Studio

1. Clona el repositorio:

   ```powershell
   git clone https://github.com/whaomi23/Bouce.git
   cd Bouce
   ```

2. Abre `Bouce.sln`.
3. Restaura los paquetes NuGet desde **Herramientas > Administrador de paquetes NuGet**.
4. Selecciona la configuración `Debug` y la plataforma `Any CPU`.
5. Ejecuta con `F5`.

### Desde una terminal

Con MSBuild disponible en las herramientas de Visual Studio:

```powershell
nuget restore Bouce.sln
msbuild Bouce.sln /t:Build /p:Configuration=Release /p:Platform="Any CPU"
.\Bouce\bin\Release\Bouce.exe
```

## Dependencias

El proyecto utiliza NuGet para administrar sus paquetes:

- [NAudio 2.1.0](https://github.com/naudio/NAudio): reproducción y administración de audio.
- Microsoft Win32 Registry.
- System Security Access Control.
- System Security Principal Windows.

La lista completa se encuentra en `Bouce/packages.config`.

## Recursos

Los recursos gráficos y auditivos están almacenados en `Bouce/Resources/` y están integrados mediante `Properties.Resources`. Esto permite que los recursos formen parte del proyecto y facilita distribuir el ejecutable sin rutas externas dependientes de la máquina.

## Compilación de distribución

Para preparar una compilación:

```powershell
msbuild Bouce.sln /t:Rebuild /p:Configuration=Release /p:Platform="Any CPU"
```

El resultado se genera en:

```text
Bouce\bin\Release\
```

No publiques archivos de salida, claves de firma ni carpetas de Visual Studio. Se excluyen mediante `.gitignore`.

## Solución de problemas

**El proyecto no encuentra las referencias de NuGet**

```powershell
nuget restore Bouce.sln
```

**Visual Studio no encuentra .NET Framework 4.7.2**

Instala el targeting pack mediante el Visual Studio Installer en **Modificar > Componentes individuales**.

**El audio no se reproduce**

Comprueba el volumen del sistema y que el dispositivo predeterminado esté disponible. El proyecto utiliza recursos de audio integrados y APIs de Windows.

## Contribuciones

Las contribuciones son bienvenidas:

1. Crea una rama desde `main`.
2. Añade cambios pequeños y comprobables.
3. Verifica que la solución compila.
4. Envía un Pull Request describiendo claramente el comportamiento modificado.
