import Vue from 'vue'
import VueRouter from 'vue-router'
import Register from '../views/RegisterView.vue'
import Login from '../views/LoginView.vue'
import Dashboard from '../views/DashboardView.vue'
import AdminUserView from '@/views/AdminUserView.vue'
import CreateCustomerView from '@/views/CreateCustomerView.vue'
import CustomerListView from '@/views/CustomerListView.vue'
import CustomerDetailsView from '@/views/CustomerDetailsView.vue'
import UpdateCustomerView from '@/views/UpdateCustomerView.vue'

import CreateContactView from '@/views/CreateContactView.vue'
import ContactListView from '@/views/ContactListView.vue'
import ContactDetailsView from '@/views/ContactDetailsView.vue'
import UpdateContactView from '@/views/UpdateContactView.vue'

import CreateNoteView from '@/views/CreateNoteView.vue'
import NoteListView from '@/views/NoteListView.vue'
import NoteDetailsView from '@/views/NoteDetailsView.vue'
import UpdateNoteView from '@/views/UpdateNoteView.vue'


Vue.use(VueRouter)

const routes = [
  { path: '/register', name: 'Register', component: Register },
   { path: '/login', name: 'Login', component: Login },
   { path: '/dashboard', name: 'Dashboard', component: Dashboard , meta: { requiresAuth: true }},
   { path: '/adminuser', name: '  AdminUserView', component: AdminUserView , meta: { requiresAuth: true }},
   { path: '/createcustomer', name: 'CreateCustomerView', component: CreateCustomerView , meta: { requiresAuth: true }},
   { path: '/customerlist', name: 'CustomerListView', component: CustomerListView, meta: { requiresAuth: true }},
   { path: '/customerdetails/:id', name: 'CustomerDetailView', component: CustomerDetailsView, meta: { requiresAuth: true }},
   { path: '/updatecustomer/:id', name: 'UpdateCustomerView', component: UpdateCustomerView, meta: { requiresAuth: true }},
   //{ path: '/deletecustomer/:id', name: 'DeleteCustomerView', component: DeleteCustomerView, meta: { requiresAuth: true }},
   { path: '/createcontact/', name: 'CreateContactView', component: CreateContactView, meta: { requiresAuth: true }},
   { path: '/contactlist', name: 'ContactListView', component: ContactListView, meta: { requiresAuth: true }},
   { path: '/contactdetails/:id', name: 'ContactDetailsView', component: ContactDetailsView, meta: { requiresAuth: true }},
   { path: '/updatecontact/:id', name: 'UpdateContactView', component: UpdateContactView, meta: { requiresAuth: true }},
   //{ path: '/deletecontact/:id', name: 'DeleteContactView', component: DeleteContacView, meta: { requiresAuth: true }},
   { path: '/createnote/', name: 'CreateNoteView', component: CreateNoteView, meta: { requiresAuth: true }},
   { path: '/notelist', name: 'NoteListView', component: NoteListView, meta: { requiresAuth: true }},
   { path: '/notedetails/:id', name: 'NoteDetailsView', component: NoteDetailsView, meta: { requiresAuth: true }},
   { path: '/updatenote/:id', name: 'UpdateNoteView', component: UpdateNoteView, meta: { requiresAuth: true }},
   //{ path: '/deletenote/:id', name: 'DeleteNoteView', component: DeleteNoteView, meta: { requiresAuth: true }},
    { path: '/', redirect: '/register' }
]
const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

const originalReplace = VueRouter.prototype.replace;
VueRouter.prototype.replace = function replace(location) {
  return originalReplace.call(this, location).catch(err => err);
};

const router = new VueRouter({
  mode: 'history',
  base: process.env.BASE_URL,
  routes
})
router.beforeEach((to, from, next) => {
  const token = localStorage.getItem("token");

  if (to.meta.requiresAuth && !token) {
    next("/login");
  } else if ((to.path === "/login" || to.path === "/register") && token) {
    // User already logged in, prevent redirect back to login
    next("/dashboard");
  } else {
    next();
  }
});
export default router
