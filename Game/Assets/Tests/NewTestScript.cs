using System;
using System.Collections;
using NUnit.Framework;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.Assertions.Comparers;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using UnityEngine.SceneManagement;

public class NewTestScript
{
    // A Test behaves as an ordinary method
    [Test]
    public void NewTestScriptSimplePasses()
    {
        // Use the Assert class to test conditions
    }

    /*Test que comprueba si el jugador se crea correctamente*/
    [Test]
    public void ShouldCreatePlayer()
    {


        //Creamos al jugador
        GameObject testPlayer = new GameObject();

        Player2_5D player = testPlayer.AddComponent<Player2_5D>();

        //Si no es null, esxiste y pasamos prueba
        Assert.IsNotNull(player);

        Object.DestroyImmediate(testPlayer);
    }

    /*Test que comprueba si al crear una plataforma esta tiene velocidad*/
    [Test]
    public void PlatformShouldMove()
    {

        //Creamos la plataforma
        GameObject testPlatform = new GameObject();

        MovingPlatform platform = testPlatform.AddComponent<MovingPlatform>();

        //Si tiene velocidad distinta de 0, pasamos prueba
        Assert.AreNotEqual(platform.speed, 0f);

        Object.DestroyImmediate(testPlatform);
    }

    /*Test que compruebe que una plataforma se mueva al lado contrario después de cruzar un límite*/
    [Test]
    public void PlatformShouldBound()
    {

        //Creamos la plataforma
        GameObject testPlatform = new GameObject();

        MovingPlatform platform = testPlatform.AddComponent<MovingPlatform>();

        //La ponemos más allá del límite
        testPlatform.transform.position = new Vector3(0f, 0f, 3.5f);

        //Establecemos una velocidad
        float ogSpeed = 1f;

        platform.speed = ogSpeed;

         //Simulación de lo que hace en el update
        if (testPlatform.transform.position.z > 3 || testPlatform.transform.position.z < -3)
        {
            platform.speed = -platform.speed;
        }
        //Si se niega la velocidad, pasamos test
        Assert.AreEqual(platform.speed, -ogSpeed);

        Object.DestroyImmediate(testPlatform);
    }

    /*Test que comprueba que la función GetObject en DragableObjects2_5D funcione*/
    [UnityTest]
    public IEnumerator GetObject_Dragable()
    {

        //Creamos cámara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos script para mover objetos
        GameObject dragable = new GameObject();
        dragable.transform.position = new Vector3(0, 0, 0);
        DragableObjects2_5D drag = dragable.AddComponent<DragableObjects2_5D>();

        //Creamos objeto a mover
        GameObject obj = new GameObject();

        obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        Rigidbody rbObj = obj.AddComponent<Rigidbody>();
        obj.tag = "Drag";


        //Calculamos posicion del objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        //Creamos cursor y lo ponemos encima del objeto
        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        var estado = new MouseState();
        estado.position = new Vector2(pixel.x, pixel.y);
        InputSystem.QueueStateEvent(raton, estado);

        yield return null;

        //Llamamos a la función
        Rigidbody rb = drag.GetObject();

        yield return null;

        InputSystem.RemoveDevice(raton);

        //Si la función devuelve el mismo rigidbody que el del objeto, funciona
        Assert.AreSame(rb,rbObj);

        Object.Destroy(obj);
        Object.Destroy(dragable);
        Object.Destroy(camara);
    }

    /*Test que comprueba que el jugador detecta el input correctamente y se mueve a la derecha*/
    [UnityTest]
    public IEnumerator ShouldMoveRight()
    {

        //Creamos al jugador
        GameObject testPlayer = new GameObject();

        testPlayer.AddComponent<Rigidbody>();

        Player2_5D player = testPlayer.AddComponent<Player2_5D>();
        testPlayer.AddComponent<CapsuleCollider>();

        yield return null; //Fotograma para que se incialice

        //Guardamos posicion inicial
        float posInicial = testPlayer.transform.position.x;

        //Creamos teclado y pulsamos d
        var keyboard = InputSystem.AddDevice<Keyboard>();
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));

        yield return null; //Fotograma para que detecte la tecla
        yield return new WaitForFixedUpdate(); //Fotograma para que se mueva

        InputSystem.RemoveDevice(keyboard);

        float posFinal = testPlayer.transform.position.x;
        
        //Si la posicion final es mayor que la inicial se ha movido a la derecha
        Assert.Greater(posFinal, posInicial);

        Object.Destroy(testPlayer);
    }


    /*Test que comprueba que el jugador detecta el input correctamente y se mueve a la izquierda*/
    [UnityTest]
    public IEnumerator ShouldMoveLeft()
    {
        //Creamos al jugador
        GameObject testPlayer = new GameObject();

        testPlayer.AddComponent<Rigidbody>();

        Player2_5D player = testPlayer.AddComponent<Player2_5D>();
        testPlayer.AddComponent<CapsuleCollider>();

        yield return null; //Fotograma para que se incialice

        //Guardamos la posicion inicial
        float posInicial = testPlayer.transform.position.x;

        //Creamos teclado y pulsamos a
        var keyboard = InputSystem.AddDevice<Keyboard>();
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));

        yield return null; //Fotograma para que detecte la tecla
        yield return new WaitForFixedUpdate(); //Fotograma para que se mueva

        InputSystem.RemoveDevice(keyboard);

        float posFinal = testPlayer.transform.position.x;

        //Si la posicion final es menor que la inicial nos hemos movido a la izquierda
        Assert.Greater(posInicial, posFinal);

        Object.Destroy(testPlayer);
    }

    /*Test que comprueba que un objeto detecta el click encima suya*/
    [UnityTest]
    public IEnumerator ShouldDetectClick()
    {

        //Creamos una cámara para detectar al objeto y cursor
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto que llevará el script para que se puedan arrastrar los objetos
        GameObject dragable = new GameObject();
        DragableObjects2_5D drag = dragable.AddComponent<DragableObjects2_5D>();

        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<Rigidbody>();
        obj.tag = "Drag";

        yield return null;

        //Calculamos la posicion del objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        //Creamos el cursor, lo ponemos encima del objeto y hacemos click
        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        var estado = new MouseState().WithButton(MouseButton.Left, true);
        estado.position = new Vector2(pixel.x, pixel.y);

        InputSystem.QueueStateEvent(raton, estado);

        yield return null;
        yield return null;

        InputSystem.RemoveDevice(raton);

        //Si la variable isActiv es true, entonces ha detectado el click
        Assert.IsTrue(drag.isActiv);

        Object.Destroy(obj);
        Object.Destroy(dragable);
        Object.Destroy(camara);
    }

    /*Test que comprueba que el jugador detecta el input correctamente y salta*/
    [UnityTest]
    public IEnumerator ShouldJump()
    {

        //Creamos al jugador
        GameObject testPlayer = new GameObject();
        testPlayer.AddComponent<Rigidbody>();
        Player2_5D player = testPlayer.AddComponent<Player2_5D>();
        testPlayer.AddComponent<CapsuleCollider>();
        testPlayer.transform.position = new Vector3(0, 2f,0);

        //Creamos el suelo
        GameObject suelo = new GameObject();
        suelo.AddComponent<BoxCollider>();
        suelo.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        suelo.AddComponent<MeshRenderer>();
        suelo.transform.position = new Vector3(0, 0, 0);
        suelo.transform.localScale = new Vector3(5f, 1f, 5f);

        yield return null; //Fotograma para que se incialice
        yield return new WaitForSeconds(2f); //Segundos para que toque el suelo

        float posInicial = testPlayer.transform.position.y;

        //Iniciamos el teclado y pulsamos el espacio
        var keyboard = InputSystem.AddDevice<Keyboard>();
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));

        yield return null; //Fotograma para que detecte la tecla
        yield return new WaitForFixedUpdate(); //Fotograma para que se mueva

        InputSystem.RemoveDevice(keyboard);

        float posFinal = testPlayer.transform.position.y;
        
        //Si la posInicial es mayor que la final,
        Assert.Greater(posFinal, posInicial);

        Object.Destroy(suelo);
        Object.Destroy(testPlayer);
    }

    /*Test que detecta si el jugador sobrepasa el límite de altura en un salto*/
    [UnityTest]
    public IEnumerator ShouldNotPassMaxJump()
    {

        //Creamos al jugador
        GameObject testPlayer = new GameObject();
        testPlayer.AddComponent<Rigidbody>();
        Player2_5D player = testPlayer.AddComponent<Player2_5D>();
        testPlayer.AddComponent<CapsuleCollider>();
        testPlayer.transform.position = new Vector3(0, 2f,0);

        //Creamos el suelo
        GameObject suelo = new GameObject();
        suelo.AddComponent<BoxCollider>();
        suelo.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        suelo.AddComponent<MeshRenderer>();
        suelo.transform.position = new Vector3(0, 0, 0);
        suelo.transform.localScale = new Vector3(5f, 1f, 5f);

        yield return null; //Fotograma para que se incialice
        yield return new WaitForSeconds(2f); //Segundos para que toque el suelo

        float posInicial = testPlayer.transform.position.y;

        //Iniciamos el teclado y pulsamos el espacio
        var keyboard = InputSystem.AddDevice<Keyboard>();
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));

        yield return null; //Fotograma para que detecte la tecla

        float alturaMaxima = 6f;
        float alturaMaximaAlc = 0f;

        float tiempo = 0f;

        //Recorremos 3 segundos, pausando cada vez que el motor de físicas ejecute
        //Esto para recoger la altura máxima en el momento exacto
        while (tiempo < 3f)
        {
            yield return new WaitForFixedUpdate(); //Fotograma para que se mueva
            tiempo += Time.fixedDeltaTime;
            alturaMaximaAlc = Math.Max(alturaMaximaAlc, testPlayer.transform.position.y);
            //Si pasamos la altura maxima, la nueva altura maxima a la que llega el jugador
        }
        InputSystem.RemoveDevice(keyboard);

        //Si la altura maxima supera a la original, no pasamos la prueba, pasamos en o.c
        Assert.GreaterOrEqual(alturaMaxima, alturaMaximaAlc);

        Object.Destroy(suelo);
        Object.Destroy(testPlayer);
    }

    /*Test que detecta que el jugador no pase un tiempo máximo en el aire después de un salto*/
    [UnityTest]
    public IEnumerator ShouldNotPassAirMaxTimeInJump()
    {
        
        //Creamos al jugador
        GameObject testPlayer = new GameObject();
        testPlayer.AddComponent<Rigidbody>();
        Player2_5D player = testPlayer.AddComponent<Player2_5D>();
        testPlayer.AddComponent<CapsuleCollider>();
        testPlayer.transform.position = new Vector3(0, 2f,0);

        //Creamos el suelo
        GameObject suelo = new GameObject();
        suelo.AddComponent<BoxCollider>();
        suelo.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        suelo.AddComponent<MeshRenderer>();
        suelo.transform.position = new Vector3(0, 0, 0);
        suelo.transform.localScale = new Vector3(5f, 1f, 5f);

        yield return null; //Fotograma para que se incialice
        yield return new WaitForSeconds(2f); //Segundos para que toque el suelo

        float posInicial = testPlayer.transform.position.y;

        //Iniciamos el teclado y pulsamos el espacio
        var keyboard = InputSystem.AddDevice<Keyboard>();
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));

        yield return null; //Fotograma para que detecte la tecla

        float alturaMaxima = 4f;

        float tiempo = 0f;

        //Recorremos 2 segundos, pausando cada vez que el motor de físicas ejecute
        //Esto para recoger la altura máxima en el momento exacto
        while (tiempo < 2f)
        {
            yield return new WaitForFixedUpdate(); //Fotograma para que se mueva
            tiempo += Time.fixedDeltaTime;

           //Cuando alcancemos la altura maxima, salimos
            if (alturaMaxima == testPlayer.transform.position.y)
            {
                break;
            }
        }


        tiempo = 0;

        //Calculamos lo que tarda el jugador en tocar el suelo
        while (!player.isGrounded)
        {
            yield return new WaitForFixedUpdate(); //Fotograma para que se mueva
            tiempo += Time.fixedDeltaTime;
        }

        InputSystem.RemoveDevice(keyboard);

        //Si es menor que el limite puesto, pasamos el test
        Assert.GreaterOrEqual(2.5f, tiempo);

        Object.Destroy(suelo);
        Object.Destroy(testPlayer);
    }

    /*Test que detecta que no se sobrepase el límite de velocidad establecido*/
    [UnityTest]
    public IEnumerator ShouldNotPassMaxSpeed()
    {

        //Creamos el jugador
        GameObject testPlayer = new GameObject();
        testPlayer.AddComponent<Rigidbody>();
        Player2_5D player = testPlayer.AddComponent<Player2_5D>();
        testPlayer.AddComponent<CapsuleCollider>();
        testPlayer.transform.position = new Vector3(0, 2f,0);

        //Creamos un suelo
        GameObject suelo = new GameObject();
        suelo.AddComponent<BoxCollider>();
        suelo.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        suelo.AddComponent<MeshRenderer>();
        suelo.transform.position = new Vector3(0, 0, 0);
        suelo.transform.localScale = new Vector3(20f, 1f, 1f);

        yield return null; //Fotograma para que se incialice
        yield return new WaitForSeconds(2f); //Segundos para que toque el suelo

        //Creamos teclado y pulsamos la tecla D para avanzar
        var keyboard = InputSystem.AddDevice<Keyboard>();
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));

        yield return null; //Fotograma para que detecte la tecla

        //Guardamos la posición inical
        float tiempo = 0f;
        var posInicial = testPlayer.transform.position.x;

        //Recorremos 3 segundos
        while (tiempo < 3f)
        {
            yield return new WaitForFixedUpdate(); //Fotograma para que se mueva
            tiempo += Time.fixedDeltaTime;
        }

        //Guardamos la posición después de moverse
        var posFinal = testPlayer.transform.position.x;

        //Calculamos la velocidad
        float vel = (posInicial - posFinal) / tiempo;

        InputSystem.RemoveDevice(keyboard);

        //Si la velocidad es menor o igual que el límite pasa la prueba
        Assert.GreaterOrEqual(10, vel);

        Object.Destroy(suelo);
        Object.Destroy(testPlayer);
    }

    /*Test que comprueba que al hacer click en un objeto y mover el cursor
      este se mueva*/
      
    [UnityTest]
    public IEnumerator ShouldMoveObject()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto que llevará el script para que se puedan arrastrar los objetos
        GameObject dragable = new GameObject();
        DragableObjects2_5D drag = dragable.AddComponent<DragableObjects2_5D>();

        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        var posInicial = obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<Rigidbody>();
        obj.tag = "Drag";

        yield return null; //Frame para que se inicialicen los componentes

        //Guardamos posición donde está el objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        // Ponemos el cursor encima y pulsamos el botón izquierdo
        var estadoInicial = new MouseState
        {
            position = new Vector2(pixel.x, pixel.y),
            delta = Vector2.zero
        }.WithButton(MouseButton.Left, true);

        InputSystem.QueueStateEvent(raton, estadoInicial);
        yield return null;
        yield return new WaitForFixedUpdate();

        // Movemos el cursor a la derecha manteniendo el botón pulsado
        int pasos = 10;
        float desplazamientoTotal = 500f;
        float pasoX = desplazamientoTotal / pasos;

        for (int i = 1; i <= pasos; i++)
        {
            var estadoArrastre = new MouseState
            {
                position = new Vector2(pixel.x + pasoX * i, pixel.y),
                delta = new Vector2(pasoX, 0f)
            }.WithButton(MouseButton.Left, true);

            InputSystem.QueueStateEvent(raton, estadoArrastre);
            yield return null;
            yield return new WaitForFixedUpdate();
        }

        InputSystem.RemoveDevice(raton);
        
        //Si la posición ahora es mayor que la original, entonces el objeto se ha movido.
        Assert.Greater(obj.transform.position.x, posInicial.x);

        Object.Destroy(obj);
        Object.Destroy(dragable);
        Object.Destroy(camara);
    }

    [UnityTest]
    public IEnumerator ShouldAttach()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto que llevará el script para que se puedan arrastrar los objetos
        GameObject dragable = new GameObject();
        DragableObjects2_5D drag = dragable.AddComponent<DragableObjects2_5D>();

        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        obj.transform.position = new Vector3(0, 0, 0);
        var objCol = obj.AddComponent<CapsuleCollider>();
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<Rigidbody>();
        objCol.isTrigger = true;
        FinalRope cuerda = obj.AddComponent<FinalRope>();
        obj.tag = "Finish";

        GameObject per = new GameObject();
        per.transform.position = new Vector3(0, 0, 0);
        per.AddComponent<CapsuleCollider>();
        per.AddComponent<Rigidbody>();
        Player2_5D player = per.AddComponent<Player2_5D>();
        per.tag = "Player";

        yield return null; //Frame para que se inicialicen los componentes

        Assert.IsTrue(cuerda.attached);

        Object.Destroy(per);
        Object.Destroy(obj);
        Object.Destroy(dragable);
        Object.Destroy(camara);
    }

    [UnityTest]
    public IEnumerator ShouldFinishLevel()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";

        //Creamos el objeto que llevará el script para que se puedan arrastrar los objetos
        GameObject dragable = new GameObject();
        DragableObjects2_5D drag = dragable.AddComponent<DragableObjects2_5D>();

        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        obj.transform.position = new Vector3(0, 0, 0);
        var objCol = obj.AddComponent<CapsuleCollider>();
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<Rigidbody>();
        objCol.isTrigger = true;
        FinalRope cuerda = obj.AddComponent<FinalRope>();
        obj.tag = "Finish";

        GameObject per = new GameObject();
        per.transform.position = new Vector3(0, 0, 0);
        per.AddComponent<CapsuleCollider>();
        per.AddComponent<Rigidbody>();
        Player2_5D player = per.AddComponent<Player2_5D>();
        per.tag = "Player";

        yield return null; //Frame para que se inicialicen los componentes

        if (cuerda.attached != true)
        {
            Assert.AreEqual(cuerda.attached, true);
        }

        //Guardamos posición donde está el objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        while (cuerda.attached)
        {
            var estadoArrastre = new MouseState
            {
                position = new Vector2(pixel.x, pixel.y - 300f),
                delta = new Vector2(0f, -5f)
            }.WithButton(MouseButton.Left, true);

            InputSystem.QueueStateEvent(raton, estadoArrastre);
            yield return null;
        }

        InputSystem.RemoveDevice(raton);
        //Si la posición ahora es mayor que la original, entonces el objeto se ha movido.
        Assert.IsFalse(cuerda.attached);

        Object.Destroy(per);
        Object.Destroy(obj);
        Object.Destroy(dragable);
        Object.Destroy(camara);
    }

    [UnityTest]
    public IEnumerator ShouldNotMovePlatformRight()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        var posInicial = obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<DragUpDownPlatforms>();
        obj.AddComponent<Rigidbody>();

        yield return null; //Frame para que se inicialicen los componentes

        //Guardamos posición donde está el objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        // Ponemos el cursor encima y pulsamos el botón izquierdo
        var estadoInicial = new MouseState
        {
            position = new Vector2(pixel.x, pixel.y),
            delta = Vector2.zero
        }.WithButton(MouseButton.Left, true);

        InputSystem.QueueStateEvent(raton, estadoInicial);
        yield return null;
        yield return new WaitForFixedUpdate();

        // Movemos el cursor a la derecha manteniendo el botón pulsado
        int pasos = 10;
        float desplazamientoTotal = 500f;
        float pasoX = desplazamientoTotal / pasos;

        for (int i = 1; i <= pasos; i++)
        {
            var estadoArrastre = new MouseState
            {
                position = new Vector2(pixel.x + pasoX * i, pixel.y),
                delta = new Vector2(pasoX, 0f)
            }.WithButton(MouseButton.Left, true);

            InputSystem.QueueStateEvent(raton, estadoArrastre);
            yield return null;
            yield return new WaitForFixedUpdate();
        }

        InputSystem.RemoveDevice(raton);
        
        //Si la posición ahora es mayor que la original, entonces el objeto se ha movido.
        Assert.AreEqual(obj.transform.position.x, posInicial.x);

        Object.Destroy(obj);
        Object.Destroy(camara);
    }

    [UnityTest]
    public IEnumerator ShouldMovePlatformUp()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        var posInicial = obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<DragUpDownPlatforms>();
        var rb = obj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        obj.tag = "UpDown";

        yield return null; //Frame para que se inicialicen los componentes

        //Guardamos posición donde está el objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        // Ponemos el cursor encima y pulsamos el botón izquierdo
        var estadoInicial = new MouseState
        {
            position = new Vector2(pixel.x, pixel.y),
            delta = Vector2.zero
        }.WithButton(MouseButton.Left, true);

        InputSystem.QueueStateEvent(raton, estadoInicial);
        yield return null;
        yield return new WaitForFixedUpdate();

        // Movemos el cursor a la derecha manteniendo el botón pulsado
        int pasos = 10;
        float desplazamientoTotal = 500f;
        float pasoX = desplazamientoTotal / pasos;

        for (int i = 1; i <= pasos; i++)
        {
            var estadoArrastre = new MouseState
            {
                position = new Vector2(pixel.x, pixel.y + pasoX * i),
                delta = new Vector2(0f, pasoX)
            }.WithButton(MouseButton.Left, true);

            InputSystem.QueueStateEvent(raton, estadoArrastre);
            yield return null;
            yield return new WaitForFixedUpdate();
        }
//hjgjhdg
        InputSystem.RemoveDevice(raton);
        
        //Si la posición ahora es mayor que la original, entonces el objeto se ha movido.
        Assert.Greater(obj.transform.position.y, posInicial.y);

        Object.Destroy(obj);
        Object.Destroy(camara);
    }

//djsk
    [UnityTest]
    public IEnumerator ShouldNotMovePlatformDown()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        var posInicial = obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<DragUpDownPlatforms>();
        var rb = obj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        obj.tag = "UpDown";

        yield return null; //Frame para que se inicialicen los componentes

        //Guardamos posición donde está el objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        // Ponemos el cursor encima y pulsamos el botón izquierdo
        var estadoInicial = new MouseState
        {
            position = new Vector2(pixel.x, pixel.y),
            delta = Vector2.zero
        }.WithButton(MouseButton.Left, true);

        InputSystem.QueueStateEvent(raton, estadoInicial);
        yield return null;
        yield return new WaitForFixedUpdate();

        // Movemos el cursor a la derecha manteniendo el botón pulsado
        int pasos = 10;
        float desplazamientoTotal = 500f;
        float pasoX = desplazamientoTotal / pasos;

        for (int i = 1; i <= pasos; i++)
        {
            var estadoArrastre = new MouseState
            {
                position = new Vector2(pixel.x, pixel.y - pasoX * i),
                delta = new Vector2(0f, -pasoX)
            }.WithButton(MouseButton.Left, true);

            InputSystem.QueueStateEvent(raton, estadoArrastre);
            yield return null;
            yield return new WaitForFixedUpdate();
        }
//hjgjhdg
        InputSystem.RemoveDevice(raton);
        
        //Si la posición ahora es mayor que la original, entonces el objeto se ha movido.
        Assert.AreEqual(obj.transform.position.y, posInicial.y);

        Object.Destroy(obj);
        Object.Destroy(camara);
    }

    [UnityTest]
    public IEnumerator ShouldMovePlatformDown()
    {

        //Creamos la camara
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";


        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        var posInicial = obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<BoxCollider>();
        DragUpDownPlatforms updow = obj.AddComponent<DragUpDownPlatforms>();
        updow.recorridoNegativo = 2;
        var rb = obj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        obj.tag = "UpDown";

        yield return null; //Frame para que se inicialicen los componentes

        //Guardamos posición donde está el objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        // Ponemos el cursor encima y pulsamos el botón izquierdo
        var estadoInicial = new MouseState
        {
            position = new Vector2(pixel.x, pixel.y),
            delta = Vector2.zero
        }.WithButton(MouseButton.Left, true);

        InputSystem.QueueStateEvent(raton, estadoInicial);
        yield return null;
        yield return new WaitForFixedUpdate();

        // Movemos el cursor a la derecha manteniendo el botón pulsado
        int pasos = 10;
        float desplazamientoTotal = 500f;
        float pasoX = desplazamientoTotal / pasos;

        for (int i = 1; i <= pasos; i++)
        {
            var estadoArrastre = new MouseState
            {
                position = new Vector2(pixel.x, pixel.y - pasoX * i),
                delta = new Vector2(0f, -pasoX)
            }.WithButton(MouseButton.Left, true);

            InputSystem.QueueStateEvent(raton, estadoArrastre);
            yield return null;
            yield return new WaitForFixedUpdate();
        }
//hjgjhdg
        InputSystem.RemoveDevice(raton);
        
        //Si la posición ahora es mayor que la original, entonces el objeto se ha movido.
        Assert.Less(obj.transform.position.y, posInicial.y);

        Object.Destroy(obj);
        Object.Destroy(camara);
    }


    [UnityTest]
    public IEnumerator ShouldReset()
    {

    var keyboard = InputSystem.AddDevice<Keyboard>();
    keyboard.MakeCurrent();

    GameObject obj = new GameObject();
    LevelRestart res = obj.AddComponent<LevelRestart>();

    float tiempo = 0f;
    float duracionMaxima = 1.2f;

    while (tiempo < duracionMaxima && !res.reset)
    {
    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.R));
    yield return null;
    yield return new WaitForFixedUpdate();
    tiempo += Time.fixedDeltaTime;
    }

    InputSystem.RemoveDevice(keyboard);

    Assert.IsTrue(res.reset);

    Object.Destroy(obj);
    }

    [UnityTest]
    public IEnumerator ShouldNotReset()
    {

    var keyboard = InputSystem.AddDevice<Keyboard>();
    keyboard.MakeCurrent();

    GameObject obj = new GameObject();
    LevelRestart res = obj.AddComponent<LevelRestart>();

    float tiempo = 0f;
    float duracionMaxima = 0.5f;

    while (tiempo < duracionMaxima && !res.reset)
    {
    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.R));
    yield return null;
    yield return new WaitForFixedUpdate();
    tiempo += Time.fixedDeltaTime;
    }

    InputSystem.RemoveDevice(keyboard);

    Assert.IsFalse(res.reset);

    Object.Destroy(obj);
    }

    [UnityTest]
    public IEnumerator ShouldDropWhenClick()
    {

        //Creamos una cámara para detectar al objeto y cursor
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";

        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        Rigidbody rb = obj.AddComponent<Rigidbody>();
        obj.AddComponent<FallDownWhenClick>();
        //sdha

        yield return null;

        //Calculamos la posicion del objeto
        Vector3 pixel = cam.WorldToScreenPoint(obj.transform.position);

        //Creamos el cursor, lo ponemos encima del objeto y hacemos click
        var raton = InputSystem.AddDevice<Mouse>();
        raton.MakeCurrent();

        var estado = new MouseState().WithButton(MouseButton.Left, true);
        estado.position = new Vector2(pixel.x, pixel.y);

        InputSystem.QueueStateEvent(raton, estado);

        yield return null;
        yield return null;

        InputSystem.RemoveDevice(raton);

        //Si la variable isActiv es true, entonces ha detectado el click
        Assert.IsTrue(rb.useGravity);

        Object.Destroy(obj);
        Object.Destroy(camara);
    }

    [UnityTest]
    public IEnumerator ShouldNotDrop()
    {

        //Creamos una cámara para detectar al objeto y cursor
        GameObject camara = new GameObject();
        Camera cam = camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(0, 0, -10);
        camara.tag = "MainCamera";

        //Creamos el objeto a arrastrar
        GameObject obj = new GameObject();
        obj.transform.position = new Vector3(0, 0, 0);
        obj.AddComponent<BoxCollider>();
        obj.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        obj.AddComponent<MeshRenderer>();
        obj.AddComponent<FallDownWhenClick>();
        Rigidbody rb = obj.AddComponent<Rigidbody>();

        yield return null;

        Assert.IsFalse(rb.useGravity);

        Object.Destroy(obj);
        Object.Destroy(camara);
    }

}