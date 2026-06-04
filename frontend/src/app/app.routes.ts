import { Routes } from '@angular/router';
import { AuthLayout } from './layouts/auth-layout/auth-layout';
import { Login } from './Component/login/login';
import { Register } from './Component/register/register';
import { MainLayout } from './layouts/main-layout/main-layout';
import { NavBar } from './Component/nav-bar/nav-bar';
import { Hotel } from './Component/hotel/hotel';
import { CardDetail } from './Component/card-detail/card-detail';
import { UserProfile } from './Component/user-profile/user-profile';

export const routes: Routes = [

    {

 path:'',
 component:AuthLayout,
 children:[

    {path:'login',component:Login},
    {path:'register',component:Register}
 ]

},
       

 {
    path:'',
    component:MainLayout,
    children:[
           {path:'hotel' , component:Hotel},
            { path: 'hotels/:id', component: CardDetail },
            {path:'user',component:UserProfile}
    ]
 }




];


