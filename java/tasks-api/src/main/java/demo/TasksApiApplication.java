package demo;

import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicInteger;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

@SpringBootApplication
public class TasksApiApplication {
    public static void main(String[] args) {
        SpringApplication.run(TasksApiApplication.class, args);
    }
}

record NewTask(String title) {}
record TaskItem(int id, String title, boolean done) {}

@RestController
class TasksController {
    private final Map<Integer, TaskItem> tasks = new ConcurrentHashMap<>();
    private final AtomicInteger nextId = new AtomicInteger();

    @GetMapping("/tasks")
    List<TaskItem> list() {
        return tasks.values().stream()
                .sorted(Comparator.comparingInt(TaskItem::id))
                .toList();
    }

    @PostMapping("/tasks")
    ResponseEntity<?> create(@RequestBody NewTask input) {
        if (input.title() == null || input.title().isBlank()) {
            return ResponseEntity.badRequest().body(Map.of("error", "title is required"));
        }
        int id = nextId.incrementAndGet();
        var task = new TaskItem(id, input.title().trim(), false);
        tasks.put(id, task);
        return ResponseEntity.created(java.net.URI.create("/tasks/" + id)).body(task);
    }

    @PutMapping("/tasks/{id}/done")
    ResponseEntity<?> done(@PathVariable int id) {
        var task = tasks.get(id);
        if (task == null) {
            return ResponseEntity.notFound().build();
        }
        var done = new TaskItem(task.id(), task.title(), true);
        tasks.put(id, done);
        return ResponseEntity.ok(done);
    }
}
