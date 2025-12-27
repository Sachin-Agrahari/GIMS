import { RouterProvider, createBrowserRouter } from "react-router-dom"
import AppLayout from "./Pages/AppLayout"
import FabricCatlog, { loader as FabricLoader } from "./Components/Fabric/FabricCatalogue"
import StyleCatlog, { loader as StyleLoader } from "./Components/Style/StyleCatalogue"
import { Provider } from "react-redux"
import { store } from "./store"




const router = createBrowserRouter([
    {
        path: "/",
        element: <AppLayout />,
        children: [
            {
                path: "/style",
                index: true,
                element: <StyleCatlog />,

            },
            {
                path: "/fabric",
                element: <FabricCatlog />,
                loader: FabricLoader
            }
        ]
    }
])

//export default function App() {
//    return <Provider store={store}>
//        <RouterProvider router={router} />
//    </Provider>

//}

class App extends React.Component {
    render() {
        return (
            <Provider store={store}>
                <RouterProvider router={router} />
            </Provider>)
    }
}


ReactDOM.render(<App />, document.getElementById('myContainer'));