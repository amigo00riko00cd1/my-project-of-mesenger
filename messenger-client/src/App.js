
import { useEffect, useRef, useState } from 'react';
import './App.css';

function BlockMessage({context, sender}){
  return(
    <div class="mb-2">
      <div class="Message bg-primary">
        {sender + "=>"}
        {context}
      </div>
    </div>
  )
}



function App() {

  const socketRef = useRef(null)
  const [messages, setMessages] = useState([])
  const [input, setInput] = useState("")

  useEffect(() => {
    socketRef.current = new WebSocket("ws://10.201.15.46:8080")

    socketRef.current.onopen = (event) => {

      console.log(event.data + " Connection")
    }

    socketRef.current.onmessage = (event) => {
      setMessages((prev) => [...prev, event.data] )
    }

    return () => {
      socketRef.current.close()
    }
  },[])

  const SendMessage = () => {
    if(socketRef.current && socketRef.current.readyState === WebSocket.OPEN){
      if(input.trim() !== ""){
        socketRef.current.send(JSON.stringify({Sender: "seismik", Recipient: "12345678", Message: input}))
      }
      setInput("")
    }
  }

  return (
    <div class="container">
      <div class="row">
        <div class="col-4 bg-danger" style={{"height" : "100vh"}}>USERS</div>
        <div class="col-8 bg-body" style={{"height" : "100vh"}}>
          <div style={{"padding" : "10px", "height" : "90%"}}>
              {messages.map((elem, i) => {
                let element = JSON.parse(elem)
                return(
                  <BlockMessage key={i} context={element.Message} sender={element.Sender}/>
                )
              })}
          </div>
          <div class="d-flex p-2" style={{"height" : "10%"}}>
            <input class="form-control" type='text' placeholder='enter message:' value={input} onChange={(e) => setInput(e.target.value)}/>
            <button class="btn btn-primary" onClick={SendMessage}>Send</button>
          </div>
        </div>
      </div>
    </div>
  );
}

export default App;
