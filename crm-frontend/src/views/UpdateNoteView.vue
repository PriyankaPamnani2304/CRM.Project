<template>
  <div class="note-page">
    <div class="form-card">
      <h2>Update Note</h2>

      <div v-if="canCreate()">
        <BaseInput
          label="Note Content"
          v-model="note.content"
          :customClass="{
            'is-invalid': errors.content.length,
            
          }"
        />
        <div v-for="err in errors.content" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Reminder Date"
          type="date"
          v-model="note.reminderDate"
          :customClass="{
            'is-invalid': errors.reminderdate.length,
            
          }"
        />
        <div
          v-for="err in errors.reminderdate"
          :key="err"
          class="text-danger small"
        >
          {{ err }}
        </div>
        <div class="status-field">
  <label class="form-label">Reminder Status</label>
         <div class="status-buttons">
            <span
              :class="[
                'reminder-completed',
                note.isReminderCompleted === true ? 'selected' : '',
              ]"
              @click="note.isReminderCompleted = true"
            >
              Completed
            </span>
            <span
              :class="[
                'reminder-pending',
                note.isReminderCompleted === false ? 'selected' : '',
              ]"
              @click="note.isReminderCompleted = false"
            >
              Pending
            </span>
          </div>
          </div>
        

        <div class="button-group">
          <BaseButton class="btn btn-secondary" @click="goback"> Cancel </BaseButton>

          <BaseButton  class="btn btn-primary"   @click="updateNote"> Update </BaseButton>
        </div>
      </div>

      <div v-else>
        <p>You do not have permission to update note.</p>
      </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";
import BaseInput from "@/components/BaseInput.vue";
import BaseButton from "@/components/BaseButton.vue";
export default {
  name: "UpdateNoteView",

  data() {
    return {
      note: {
        content: "",
        reminderDate: null,
        isReminderCompleted: false,
      },
      errors: {
        content: [],
        reminderdate: [],
        isremindercompleted: [],
      },
    };
  },
  computed: {
    role() {
      return this.$store.state.user.role;
    },
  },
  mounted() {
    if (this.canCreate()) {
    this.fetchNote();
  }
  },
  components: {
    BaseButton,
    BaseInput,
  },
  watch: {
    "note.content"() {
      this.errors.content = [];
    },
    "note.reminderDate"() {
      this.errors.reminderdate = [];
    },
    "note.isReminderCompleted"() {
      this.errors.isremindercompleted = [];
    },
  },
  methods: {
    canCreate() {
      return ["Admin", "SalesRep"].includes(this.role);
    },
    validateForm() {
      this.errors.content = [];
      this.errors.reminderdate = [];
      this.errors.isremindercompleted = [];

      if (!this.note.content.trim()) {
        this.errors.content.push("Content is required");
      }

      if (this.note.reminderDate) {
       
        const dateValue = new Date(this.note.reminderDate);
        if (isNaN(dateValue.getTime())) {
          this.errors.reminderdate.push("Reminder Date must be a valid date");
        }
      }
      if (typeof this.note.isReminderCompleted !== "boolean") {
    this.errors.isremindercompleted.push("Select Completed or Pending");}
  
  return !this.errors.content.length && !this.errors.isremindercompleted.length && !this.errors.reminderdate.length;
      }  
    ,
    async updateNote() {
      const isChanged =
        JSON.stringify(this.note) !== JSON.stringify(this.originalNote);

      if (!isChanged) {
       this.$toast.error("No Changes Detected!");
        return;
      }
      try {
        const response = await api.put(`/note/${this.$route.params.id}`, {
          content: this.note.content,
          reminderDate: this.note.reminderDate,
          isReminderCompleted: this.note.isReminderCompleted,
        });

        this.$toast.success("Note updated successfully!");

        console.log("updated:", response.data);

        this.note = {
          content: "",
          reminderDate: null,
          isReminderCompleted: false,
        };
        this.$router.push("/notelist");
      } catch (err) {
        if (!err.response) {
         this.$toast.error("Network error Server may be down!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;
        const error = err.response.data.errors;
        if (status === 404) {
          this.$toast.error(message || "Not Found !");
          this.$router.push("/notelist");
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
          this.$router.push("/notelist");
        } else if (status === 401) {
         this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else if (status === 400 && message) {
         this.$toast.error(message || "Invalid Request !");
        } else if (status === 400 && error) {
          Object.keys(err.response.data.errors).forEach((key) => {
            this.errors[key.toLowerCase()] = err.response.data.errors[key]; // lowercase to match data keys
          });
        } else {
            this.$toast.error("An unexpected error occcured!");
        }
      }
    },
    async fetchNote() {
      
      try {
        const response = await api.get(`/note/${this.$route.params.id}`);

        const data = response.data;

        this.note = {
          content: data.content,
          reminderDate: data.reminderDate
            ? data.reminderDate.slice(0, 10)
            : null,
          isReminderCompleted: data.isReminderCompleted,
        };

        this.originalNote = { ...this.note };
      } catch (err) {
        if (!err.response) {
             this.$toast.error("Network error Server may be down!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
           this.$toast.error(message || "Not Found !");
          this.$router.push("/notelist");
        } else if (status === 403) {
         this.$toast.error(message || "You are not allowed !");
          this.$router.push("/notelist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
           this.$toast.error("An unexpected error occcured!");
        }
      }
    },
    goback() {
      this.$router.back()
    },
  }};

</script>
<style scoped>
.note-page {
  min-height: 100vh;
  background: linear-gradient(180deg, #eef2f7 0%, #f8fafc 100%);
  padding: 20px;
}

.form-card {
  max-width: 450px;
  margin: 50px auto;
  padding: 20px;
  background-color: white;
  border-radius: 10px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  display: flex;
  flex-direction: column;
  gap: 15px;
}
.button-group {
  display: flex;
  justify-content: flex-end;
  align-items: space-between;
  gap: 10px;

  gap: 12px;
  margin-top: 20px;
}
@media (max-width: 480px) {
  .form-card {
    max-width: 90%;
    padding: 15px;
  }
}
.status-buttons {
  display: flex;
  gap: 12px;
  cursor: pointer;
}

.reminder-completed {
  color: #1976d2; /* blue */
  font-weight: 600;
  font-size: 0.85rem;
}
.reminder-pending {
  color: #ff9800; /* orange */
  font-weight: 600;
  font-size: 0.85rem;
}
/* Reminder Status */
/* Reminder Status */
.reminder-completed,
.reminder-pending {
  display: inline-flex; /* align dot + text */
  align-items: center; /* vertically center */
  gap: 4px; /* space between dot and text */
  font-weight: 600;
  font-size: 0.85rem;
}

/* Dot before text */
.reminder-completed::before,
.reminder-pending::before {
  content: "";
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
}

/* Dot colors */
.reminder-completed::before {
  background-color: #1976d2; /* blue */
}

.reminder-pending::before {
  background-color: #ff9800; /* orange */
}
.reminder-completed::before,
.reminder-pending::before {
  content: "";
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
  background-color: #cbd5f5;
}

.reminder-completed.selected::before {
  background-color: #1976d2;
}

.reminder-pending.selected::before {
  background-color: #ff9800;
}
.form-card h2 {
  font-size: 1.5rem;
  font-weight: 600;
  color: #1e293b;
  margin-bottom: 5px;
}
</style>
