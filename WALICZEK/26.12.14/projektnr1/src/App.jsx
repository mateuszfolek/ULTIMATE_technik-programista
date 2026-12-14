import './App.css'
import ImieNazwisko from './components/ImieNazwisko';
import Dane from './components/Dane';


function App() {

  //czesc 1 to logila
  //czesc 2 to render, czyli widok na stronie
  return(
    <>
    <ImieNazwisko
    imie = "Jack"
    nazwisko = "Reacher"
    adres = "USA, New York"/>
     < br/>
    <ImieNazwisko
    imie = "Kacpi"
    nazwisko = "Mikson"
    adres = "USA, Los Angeles"/>
    <br />
    <ImieNazwisko
    imie = "Kabanos"
    nazwisko = "Tarczynski"
    adres = "PL, Frydek
    "/>
     <br />
    <ImieNazwisko
    imie = "Filip"
    nazwisko = "slaszi"
    adres = "Namibia, Serowe
    "/>

    <hr/>
    <Dane/>
    </>
  )
}

export default App
